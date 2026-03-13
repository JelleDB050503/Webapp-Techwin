import { useParams, useNavigate } from 'react-router';
import {
  CheckCircle2,
  AlertCircle,
  Clock,
  Package,
  FileText,
  Camera,
  PenLine,
  Download,
  ArrowLeft,
  Building2,
  Phone,
  MapPin,
  Users,
  Printer,
} from 'lucide-react';
import { Layout } from '../Layout';
import { useAppContext } from '../../context/AppContext';
import { InstallationItem } from '../../data/mockData';

function StatusIcon({ status }: { status: InstallationItem['status'] }) {
  if (status === 'Installed') return <CheckCircle2 size={15} className="text-green-500 flex-shrink-0" />;
  if (status === 'Issue') return <AlertCircle size={15} className="text-red-500 flex-shrink-0" />;
  return <Clock size={15} className="text-slate-400 flex-shrink-0" />;
}

export function ReportScreen() {
  const { id: worksiteId } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { getWorksite } = useAppContext();

  const worksite = getWorksite(worksiteId || '');

  if (!worksite) {
    return (
      <Layout title="Not Found">
        <div className="text-center py-20">
          <p className="text-slate-500">Worksite not found</p>
        </div>
      </Layout>
    );
  }

  const installedItems = worksite.items.filter((i) => i.status === 'Installed');
  const pendingItems = worksite.items.filter((i) => i.status === 'Pending');
  const issueItems = worksite.items.filter((i) => i.status === 'Issue');
  const totalPhotos = worksite.items.reduce((acc, i) => acc + i.photos.length, 0);
  const followUpNotes = worksite.notes.filter((n) => n.isFollowUp);
  const totalCost = worksite.materials.reduce(
    (acc, m) => acc + m.quantity * m.pricePerUnit,
    0
  );

  const completionPercent =
    worksite.items.length > 0
      ? Math.round((installedItems.length / worksite.items.length) * 100)
      : 0;

  const today = new Date().toLocaleDateString('en-GB', {
    weekday: 'long',
    year: 'numeric',
    month: 'long',
    day: 'numeric',
  });

  const handlePrint = () => window.print();

  return (
    <Layout
      title="Worksite Report"
      showBack
      backPath={`/worksite/${worksiteId}`}
      rightSlot={
        <button
          onClick={handlePrint}
          className="flex items-center gap-1.5 bg-white/10 px-3 py-1.5 rounded-lg text-sm text-white hover:bg-white/20 transition-colors"
        >
          <Printer size={15} />
          Print
        </button>
      }
    >
      {/* Report header */}
      <div className="bg-[#1b3a6b] rounded-2xl p-5 mb-4 text-white">
        <div className="flex items-start justify-between">
          <div>
            <div className="flex items-center gap-2 mb-1">
              <Building2 size={16} className="text-blue-300" />
              <span className="text-blue-200 text-sm uppercase tracking-wide">
                {worksite.projectType}
              </span>
            </div>
            <h2 className="text-white">{worksite.address}</h2>
            <div className="flex items-center gap-1 mt-0.5">
              <MapPin size={12} className="text-blue-300" />
              <span className="text-blue-200 text-sm">
                {worksite.postalCode} {worksite.city}
              </span>
            </div>
          </div>
          <div className="text-right">
            <div
              className={`text-xs px-2 py-1 rounded-full font-medium ${
                worksite.status === 'Completed'
                  ? 'bg-green-500/30 text-green-300'
                  : worksite.status === 'In Progress'
                  ? 'bg-amber-500/30 text-amber-300'
                  : 'bg-white/10 text-blue-300'
              }`}
            >
              {worksite.status}
            </div>
          </div>
        </div>

        <div className="mt-3 pt-3 border-t border-white/20 grid grid-cols-2 gap-3">
          <div className="flex items-center gap-2 text-sm">
            <Phone size={13} className="text-blue-300" />
            <span className="text-blue-100">{worksite.contactPerson}</span>
          </div>
          <div className="flex items-center gap-2 text-sm">
            <Users size={13} className="text-blue-300" />
            <span className="text-blue-100">{worksite.crew.length} crew member{worksite.crew.length > 1 ? 's' : ''}</span>
          </div>
        </div>

        <div className="text-xs text-blue-300 mt-2">{today}</div>
      </div>

      {/* Summary stats */}
      <div className="grid grid-cols-2 gap-3 mb-4">
        <div className="col-span-2 bg-white rounded-2xl border border-slate-100 p-4 shadow-sm">
          <div className="flex items-center justify-between mb-2">
            <span className="text-sm font-medium text-slate-700">Installation Progress</span>
            <span className="text-sm font-bold text-[#1b3a6b]">{completionPercent}%</span>
          </div>
          <div className="h-3 bg-slate-100 rounded-full overflow-hidden">
            <div
              className="h-full rounded-full transition-all"
              style={{
                width: `${completionPercent}%`,
                background:
                  completionPercent === 100
                    ? '#16a34a'
                    : completionPercent > 50
                    ? '#f97316'
                    : '#1b3a6b',
              }}
            />
          </div>
          <div className="flex items-center gap-4 mt-2 text-xs text-slate-500">
            <span className="flex items-center gap-1">
              <span className="w-2 h-2 rounded-full bg-green-500" />
              {installedItems.length} installed
            </span>
            <span className="flex items-center gap-1">
              <span className="w-2 h-2 rounded-full bg-red-500" />
              {issueItems.length} issues
            </span>
            <span className="flex items-center gap-1">
              <span className="w-2 h-2 rounded-full bg-slate-300" />
              {pendingItems.length} pending
            </span>
          </div>
        </div>

        <div className="bg-white rounded-2xl border border-slate-100 p-4 shadow-sm text-center">
          <div className="flex items-center justify-center gap-2 mb-1">
            <Camera size={16} className="text-slate-400" />
          </div>
          <p className="text-2xl font-bold text-[#1b3a6b]">{totalPhotos}</p>
          <p className="text-xs text-slate-500 mt-0.5">Photos taken</p>
        </div>

        <div className="bg-white rounded-2xl border border-slate-100 p-4 shadow-sm text-center">
          <div className="flex items-center justify-center gap-2 mb-1">
            <AlertCircle size={16} className="text-orange-400" />
          </div>
          <p className="text-2xl font-bold text-orange-500">{followUpNotes.length}</p>
          <p className="text-xs text-slate-500 mt-0.5">Follow-up actions</p>
        </div>
      </div>

      {/* Installation items */}
      <div className="bg-white rounded-2xl border border-slate-100 mb-4 shadow-sm overflow-hidden">
        <div className="flex items-center gap-2 px-4 py-3 border-b border-slate-100 bg-slate-50">
          <Package size={16} className="text-[#1b3a6b]" />
          <h3 className="text-slate-800">Installation Items</h3>
          <span className="ml-auto text-xs text-slate-500">{worksite.items.length} total</span>
        </div>
        <div className="divide-y divide-slate-50">
          {worksite.items.map((item) => (
            <div key={item.id} className="flex items-center gap-3 px-4 py-3">
              <StatusIcon status={item.status} />
              <div className="flex-1 min-w-0">
                <p className="text-slate-800 text-sm truncate">{item.description}</p>
                <p className="text-xs text-slate-400">
                  {item.floor} · {item.location} · qty {item.quantity}
                </p>
              </div>
              <div className="flex items-center gap-2">
                {item.photos.length > 0 && (
                  <span className="text-xs text-slate-400 flex items-center gap-0.5">
                    <Camera size={11} /> {item.photos.length}
                  </span>
                )}
                <span
                  className={`text-xs px-2 py-0.5 rounded-full font-medium ${
                    item.status === 'Installed'
                      ? 'bg-green-100 text-green-700'
                      : item.status === 'Issue'
                      ? 'bg-red-100 text-red-700'
                      : 'bg-slate-100 text-slate-600'
                  }`}
                >
                  {item.status}
                </span>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* Remarks */}
      {worksite.notes.length > 0 && (
        <div className="bg-white rounded-2xl border border-slate-100 mb-4 shadow-sm overflow-hidden">
          <div className="flex items-center gap-2 px-4 py-3 border-b border-slate-100 bg-slate-50">
            <FileText size={16} className="text-[#1b3a6b]" />
            <h3 className="text-slate-800">Remarks & Notes</h3>
          </div>
          <div className="divide-y divide-slate-50">
            {worksite.notes.map((note) => (
              <div key={note.id} className="px-4 py-3">
                <div className="flex items-start gap-2">
                  {note.isFollowUp && (
                    <AlertCircle size={14} className="text-orange-400 mt-0.5 flex-shrink-0" />
                  )}
                  <div>
                    <p className="text-slate-700 text-sm">{note.text}</p>
                    <p className="text-xs text-slate-400 mt-1">
                      {note.author} · {note.createdAt}
                      {note.assignedTo && ` · → ${note.assignedTo}`}
                    </p>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Materials */}
      {worksite.materials.length > 0 && (
        <div className="bg-white rounded-2xl border border-slate-100 mb-4 shadow-sm overflow-hidden">
          <div className="flex items-center gap-2 px-4 py-3 border-b border-slate-100 bg-slate-50">
            <Package size={16} className="text-[#1b3a6b]" />
            <h3 className="text-slate-800">Materials Used</h3>
          </div>
          <div className="divide-y divide-slate-50">
            {worksite.materials.map((m) => (
              <div key={m.id} className="flex items-center justify-between px-4 py-3">
                <div>
                  <p className="text-slate-800 text-sm">{m.name}</p>
                  <p className="text-xs text-slate-400">
                    {m.articleCode} · {m.quantity} {m.unit}
                  </p>
                </div>
                <span className="text-slate-700 text-sm font-medium">
                  €{(m.quantity * m.pricePerUnit).toFixed(2)}
                </span>
              </div>
            ))}
          </div>
          <div className="px-4 py-3 bg-slate-50 border-t border-slate-100 flex items-center justify-between">
            <span className="text-slate-600 text-sm font-medium">Total materials</span>
            <span className="text-[#1b3a6b] font-bold">€{totalCost.toFixed(2)}</span>
          </div>
        </div>
      )}

      {/* Signature */}
      {worksite.signatureData && (
        <div className="bg-white rounded-2xl border border-slate-100 mb-4 shadow-sm overflow-hidden">
          <div className="flex items-center gap-2 px-4 py-3 border-b border-slate-100 bg-slate-50">
            <PenLine size={16} className="text-[#1b3a6b]" />
            <h3 className="text-slate-800">Customer Sign-off</h3>
            <span className="ml-auto text-xs bg-green-100 text-green-700 px-2 py-0.5 rounded-full font-medium">
              ✓ Signed
            </span>
          </div>
          <div className="p-4">
            <p className="text-sm text-slate-600 mb-2">
              Signed by:{' '}
              <span className="font-medium text-slate-800">{worksite.customerName}</span>
            </p>
            <div className="border border-slate-200 rounded-xl overflow-hidden bg-slate-50">
              <img
                src={worksite.signatureData}
                alt="Customer signature"
                className="w-full max-h-32 object-contain"
              />
            </div>
          </div>
        </div>
      )}

      {/* Action buttons */}
      <div className="grid grid-cols-2 gap-3 pb-4">
        {!worksite.signatureData && (
          <button
            onClick={() => navigate(`/worksite/${worksiteId}/signature`)}
            className="h-14 rounded-2xl bg-[#1b3a6b] text-white flex items-center justify-center gap-2 font-medium shadow-md active:scale-98 transition-all"
          >
            <PenLine size={18} />
            Get Signature
          </button>
        )}
        <button
          onClick={() => alert('PDF generation would be implemented with a backend service.')}
          className={`h-14 rounded-2xl bg-orange-500 text-white flex items-center justify-center gap-2 font-medium shadow-md active:scale-98 transition-all ${
            !worksite.signatureData ? '' : 'col-span-2'
          }`}
        >
          <Download size={18} />
          Generate PDF
        </button>
      </div>

      <button
        onClick={() => navigate(`/worksite/${worksiteId}`)}
        className="w-full h-12 rounded-2xl border-2 border-slate-200 text-slate-600 flex items-center justify-center gap-2 text-sm font-medium mb-4 hover:border-slate-300 transition-colors"
      >
        <ArrowLeft size={16} />
        Back to Worksite
      </button>
    </Layout>
  );
}
