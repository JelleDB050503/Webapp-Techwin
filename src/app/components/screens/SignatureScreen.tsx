import { useRef, useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router';
import { PenLine, Trash2, CheckCircle2, User } from 'lucide-react';
import { Layout } from '../Layout';
import { useAppContext } from '../../context/AppContext';

export function SignatureScreen() {
  const { id: worksiteId } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { getWorksite, saveSignature } = useAppContext();

  const canvasRef = useRef<HTMLCanvasElement>(null);
  const [isDrawing, setIsDrawing] = useState(false);
  const [hasSignature, setHasSignature] = useState(false);
  const [customerName, setCustomerName] = useState('');
  const [confirmed, setConfirmed] = useState(false);
  const lastPos = useRef<{ x: number; y: number } | null>(null);

  const worksite = getWorksite(worksiteId || '');

  useEffect(() => {
    if (worksite?.customerName) setCustomerName(worksite.customerName);
  }, [worksite]);

  const getPos = (
    e: React.MouseEvent<HTMLCanvasElement> | React.TouchEvent<HTMLCanvasElement>
  ) => {
    const canvas = canvasRef.current!;
    const rect = canvas.getBoundingClientRect();
    const scaleX = canvas.width / rect.width;
    const scaleY = canvas.height / rect.height;

    if ('touches' in e) {
      return {
        x: (e.touches[0].clientX - rect.left) * scaleX,
        y: (e.touches[0].clientY - rect.top) * scaleY,
      };
    }
    return {
      x: (e.clientX - rect.left) * scaleX,
      y: (e.clientY - rect.top) * scaleY,
    };
  };

  const startDrawing = (
    e: React.MouseEvent<HTMLCanvasElement> | React.TouchEvent<HTMLCanvasElement>
  ) => {
    e.preventDefault();
    setIsDrawing(true);
    lastPos.current = getPos(e);
  };

  const draw = (
    e: React.MouseEvent<HTMLCanvasElement> | React.TouchEvent<HTMLCanvasElement>
  ) => {
    e.preventDefault();
    if (!isDrawing || !lastPos.current) return;

    const canvas = canvasRef.current!;
    const ctx = canvas.getContext('2d')!;
    const pos = getPos(e);

    ctx.beginPath();
    ctx.moveTo(lastPos.current.x, lastPos.current.y);
    ctx.lineTo(pos.x, pos.y);
    ctx.strokeStyle = '#1b3a6b';
    ctx.lineWidth = 2.5;
    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
    ctx.stroke();

    lastPos.current = pos;
    setHasSignature(true);
  };

  const stopDrawing = () => {
    setIsDrawing(false);
    lastPos.current = null;
  };

  const clearSignature = () => {
    const canvas = canvasRef.current!;
    const ctx = canvas.getContext('2d')!;
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    setHasSignature(false);
    setConfirmed(false);
  };

  const handleConfirm = () => {
    if (!hasSignature || !customerName.trim() || !worksiteId) return;
    const canvas = canvasRef.current!;
    const signatureData = canvas.toDataURL('image/png');
    saveSignature(worksiteId, customerName.trim(), signatureData);
    setConfirmed(true);
    setTimeout(() => navigate(`/worksite/${worksiteId}/report`), 1200);
  };

  if (!worksite) {
    return (
      <Layout title="Not Found">
        <div className="text-center py-20">
          <p className="text-slate-500">Worksite not found</p>
        </div>
      </Layout>
    );
  }

  const installedCount = worksite.items.filter((i) => i.status === 'Installed').length;

  return (
    <Layout
      title="Customer Signature"
      showBack
      backPath={`/worksite/${worksiteId}`}
    >
      {/* Summary card */}
      <div className="bg-[#1b3a6b] rounded-2xl p-4 mb-4 text-white">
        <h2 className="text-white mb-1">{worksite.address}</h2>
        <p className="text-blue-200 text-sm">{worksite.postalCode} {worksite.city}</p>
        <div className="flex items-center gap-3 mt-3">
          <div className="bg-white/10 rounded-xl px-3 py-2 text-center">
            <p className="text-xl font-bold text-white">{installedCount}</p>
            <p className="text-xs text-blue-200">Installed</p>
          </div>
          <div className="bg-white/10 rounded-xl px-3 py-2 text-center">
            <p className="text-xl font-bold text-white">{worksite.items.length}</p>
            <p className="text-xs text-blue-200">Total items</p>
          </div>
          <div className="bg-white/10 rounded-xl px-3 py-2 text-center">
            <p className="text-xl font-bold text-white">{worksite.materials.length}</p>
            <p className="text-xs text-blue-200">Materials</p>
          </div>
        </div>
      </div>

      {/* Customer name */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <label className="text-sm font-medium text-slate-700 mb-2 flex items-center gap-2">
          <User size={16} className="text-[#1b3a6b]" />
          Customer name
        </label>
        <input
          type="text"
          value={customerName}
          onChange={(e) => setCustomerName(e.target.value)}
          placeholder="Enter customer full name..."
          className="w-full h-12 px-4 border border-slate-200 rounded-xl text-slate-700 placeholder-slate-400 focus:outline-none focus:border-[#1b3a6b]"
        />
      </div>

      {/* Signature pad */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <div className="flex items-center justify-between mb-3">
          <label className="text-sm font-medium text-slate-700 flex items-center gap-2">
            <PenLine size={16} className="text-[#1b3a6b]" />
            Customer signature
          </label>
          {hasSignature && (
            <button
              onClick={clearSignature}
              className="flex items-center gap-1.5 text-sm text-red-500 hover:text-red-700 bg-red-50 px-3 py-1.5 rounded-lg transition-colors"
            >
              <Trash2 size={14} />
              Clear
            </button>
          )}
        </div>

        <div className="relative border-2 border-dashed border-slate-200 rounded-xl overflow-hidden bg-slate-50 touch-none">
          {!hasSignature && (
            <div className="absolute inset-0 flex items-center justify-center pointer-events-none">
              <div className="text-center">
                <PenLine size={28} className="text-slate-300 mx-auto mb-2" />
                <p className="text-slate-400 text-sm">Sign here</p>
              </div>
            </div>
          )}
          <canvas
            ref={canvasRef}
            width={800}
            height={250}
            className="w-full cursor-crosshair"
            style={{ height: '200px', touchAction: 'none' }}
            onMouseDown={startDrawing}
            onMouseMove={draw}
            onMouseUp={stopDrawing}
            onMouseLeave={stopDrawing}
            onTouchStart={startDrawing}
            onTouchMove={draw}
            onTouchEnd={stopDrawing}
          />
        </div>

        <p className="text-xs text-slate-400 text-center mt-2">
          By signing above, the customer confirms that all listed installation work has been completed.
        </p>
      </div>

      {/* Confirm button */}
      <button
        onClick={handleConfirm}
        disabled={!hasSignature || !customerName.trim()}
        className={`w-full h-16 rounded-2xl text-white font-semibold text-lg flex items-center justify-center gap-3 shadow-lg active:scale-98 transition-all mb-4 ${
          confirmed
            ? 'bg-green-500'
            : hasSignature && customerName.trim()
            ? 'bg-orange-500 shadow-orange-200'
            : 'bg-slate-300'
        }`}
      >
        {confirmed ? (
          <>
            <CheckCircle2 size={22} />
            Confirmed — Opening Report...
          </>
        ) : (
          <>
            <CheckCircle2 size={22} />
            Confirm & Sign Off
          </>
        )}
      </button>

      {(!hasSignature || !customerName.trim()) && (
        <p className="text-center text-slate-400 text-sm mb-4">
          {!customerName.trim()
            ? 'Enter customer name to continue'
            : 'Draw signature above to continue'}
        </p>
      )}
    </Layout>
  );
}
