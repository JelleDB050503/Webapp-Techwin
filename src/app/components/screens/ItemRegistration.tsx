import { useState } from 'react';
import { useNavigate, useParams } from 'react-router';
import {
  CheckCircle2,
  AlertCircle,
  Clock,
  Camera,
  Barcode,
  MapPin,
  X,
  Save,
  Image,
} from 'lucide-react';
import { Layout } from '../Layout';
import { useAppContext } from '../../context/AppContext';
import { ItemStatus } from '../../data/mockData';

const FLOORS = ['Ground floor', '1st floor', '2nd floor', '3rd floor', 'Basement', 'Rooftop'];

export function ItemRegistration() {
  const { id: worksiteId, itemId } = useParams<{ id: string; itemId: string }>();
  const navigate = useNavigate();
  const { getWorksite, updateItemStatus } = useAppContext();

  const worksite = getWorksite(worksiteId || '');
  const item = worksite?.items.find((i) => i.id === itemId);

  const [status, setStatus] = useState<ItemStatus>(item?.status || 'Pending');
  const [remark, setRemark] = useState(item?.remark || '');
  const [floor, setFloor] = useState(item?.floor || FLOORS[0]);
  const [photos, setPhotos] = useState<string[]>(item?.photos || []);
  const [saved, setSaved] = useState(false);

  if (!worksite || !item) {
    return (
      <Layout title="Not Found">
        <div className="text-center py-20">
          <p className="text-slate-500">Item not found</p>
        </div>
      </Layout>
    );
  }

  const handleSave = () => {
    updateItemStatus(worksiteId!, itemId!, status, remark, photos);
    setSaved(true);
    setTimeout(() => navigate(`/worksite/${worksiteId}`), 1000);
  };

  const handleMockPhoto = () => {
    const mockPhotos = [
      'https://images.unsplash.com/photo-1504307651254-35680f356dfd?w=400',
      'https://images.unsplash.com/photo-1581094794329-c8112a89af12?w=400',
      'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=400',
    ];
    const randomPhoto = mockPhotos[Math.floor(Math.random() * mockPhotos.length)];
    setPhotos((prev) => [...prev, randomPhoto]);
  };

  const removePhoto = (index: number) => {
    setPhotos((prev) => prev.filter((_, i) => i !== index));
  };

  const STATUS_OPTIONS: {
    value: ItemStatus;
    label: string;
    icon: React.ReactNode;
    activeClass: string;
    inactiveClass: string;
  }[] = [
    {
      value: 'Installed',
      label: 'Installed',
      icon: <CheckCircle2 size={22} />,
      activeClass: 'bg-green-500 border-green-500 text-white',
      inactiveClass: 'border-slate-200 bg-white text-slate-500 hover:border-green-300',
    },
    {
      value: 'Issue',
      label: 'Issue',
      icon: <AlertCircle size={22} />,
      activeClass: 'bg-red-500 border-red-500 text-white',
      inactiveClass: 'border-slate-200 bg-white text-slate-500 hover:border-red-300',
    },
    {
      value: 'Pending',
      label: 'Pending',
      icon: <Clock size={22} />,
      activeClass: 'bg-slate-500 border-slate-500 text-white',
      inactiveClass: 'border-slate-200 bg-white text-slate-500 hover:border-slate-300',
    },
  ];

  return (
    <Layout
      title={item.description}
      showBack
      backPath={`/worksite/${worksiteId}`}
    >
      {/* Item header */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <div className="flex items-start gap-3">
          <div className="w-12 h-12 rounded-xl bg-[#1b3a6b]/8 flex items-center justify-center flex-shrink-0">
            <span className="text-[#1b3a6b] font-bold text-xs text-center leading-tight">
              {item.type.split(' ').map((w) => w[0]).join('')}
            </span>
          </div>
          <div>
            <h2 className="text-slate-800">{item.description}</h2>
            <div className="flex items-center gap-2 mt-1 flex-wrap">
              <span className="text-xs bg-blue-100 text-blue-700 px-2 py-0.5 rounded-full">{item.type}</span>
              <span className="text-xs text-slate-500 flex items-center gap-1">
                <MapPin size={10} /> {item.location}
              </span>
              <span className="text-xs text-slate-500">Qty: {item.quantity}</span>
            </div>
          </div>
        </div>

        {/* Barcode scan */}
        <button className="mt-3 w-full flex items-center justify-center gap-2 h-10 rounded-xl bg-slate-50 border border-slate-200 text-slate-500 text-sm hover:bg-slate-100 transition-colors">
          <Barcode size={16} />
          Scan item barcode
        </button>
      </div>

      {/* Floor/Location */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <label className="text-sm font-medium text-slate-700 mb-2 block">Floor / Location</label>
        <div className="flex gap-2 flex-wrap">
          {FLOORS.map((f) => (
            <button
              key={f}
              onClick={() => setFloor(f)}
              className={`h-9 px-3 rounded-lg text-sm font-medium transition-all active:scale-95 ${
                floor === f
                  ? 'bg-[#1b3a6b] text-white'
                  : 'bg-slate-50 text-slate-600 border border-slate-200 hover:border-slate-300'
              }`}
            >
              {f}
            </button>
          ))}
        </div>
      </div>

      {/* Installation status */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <label className="text-sm font-medium text-slate-700 mb-3 block">
          Installation Status
        </label>
        <div className="grid grid-cols-3 gap-3">
          {STATUS_OPTIONS.map((opt) => (
            <button
              key={opt.value}
              onClick={() => setStatus(opt.value)}
              className={`flex flex-col items-center justify-center gap-2 h-20 rounded-2xl border-2 font-medium text-sm transition-all active:scale-95 ${
                status === opt.value ? opt.activeClass : opt.inactiveClass
              }`}
            >
              {opt.icon}
              {opt.label}
            </button>
          ))}
        </div>
      </div>

      {/* Remark */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <label className="text-sm font-medium text-slate-700 mb-2 block">
          Installation Remark
        </label>
        <textarea
          value={remark}
          onChange={(e) => setRemark(e.target.value)}
          placeholder="Add notes about this installation (optional)..."
          rows={3}
          className="w-full border border-slate-200 rounded-xl p-3 text-slate-700 text-sm placeholder-slate-400 focus:outline-none focus:border-[#1b3a6b] resize-none"
        />
      </div>

      {/* Photos */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-6 shadow-sm">
        <div className="flex items-center justify-between mb-3">
          <label className="text-sm font-medium text-slate-700">
            Photos ({photos.length})
          </label>
          <button
            onClick={handleMockPhoto}
            className="flex items-center gap-2 bg-[#1b3a6b] text-white px-4 py-2 rounded-xl text-sm font-medium active:scale-95 transition-all shadow-sm"
          >
            <Camera size={16} />
            Take Photo
          </button>
        </div>

        {photos.length > 0 ? (
          <div className="grid grid-cols-3 gap-2">
            {photos.map((photo, i) => (
              <div key={i} className="relative aspect-square rounded-xl overflow-hidden bg-slate-100">
                <img src={photo} alt={`Photo ${i + 1}`} className="w-full h-full object-cover" />
                <button
                  onClick={() => removePhoto(i)}
                  className="absolute top-1.5 right-1.5 w-6 h-6 bg-black/60 rounded-full flex items-center justify-center active:scale-95"
                >
                  <X size={12} className="text-white" />
                </button>
              </div>
            ))}
            <button
              onClick={handleMockPhoto}
              className="aspect-square rounded-xl border-2 border-dashed border-slate-200 flex flex-col items-center justify-center gap-1 text-slate-400 hover:border-blue-300 hover:text-blue-400 transition-colors"
            >
              <Image size={20} />
              <span className="text-xs">Add</span>
            </button>
          </div>
        ) : (
          <div className="border-2 border-dashed border-slate-200 rounded-xl p-8 text-center">
            <Camera size={28} className="text-slate-300 mx-auto mb-2" />
            <p className="text-slate-400 text-sm">No photos added yet</p>
            <p className="text-slate-300 text-xs mt-0.5">
              Tap "Take Photo" to capture
            </p>
          </div>
        )}
      </div>

      {/* Save button */}
      <button
        onClick={handleSave}
        className={`w-full h-16 rounded-2xl text-white font-semibold text-lg flex items-center justify-center gap-3 shadow-lg active:scale-98 transition-all mb-4 ${
          saved
            ? 'bg-green-500'
            : 'bg-orange-500 shadow-orange-200'
        }`}
      >
        {saved ? (
          <>
            <CheckCircle2 size={22} />
            Saved!
          </>
        ) : (
          <>
            <Save size={22} />
            Save Registration
          </>
        )}
      </button>
    </Layout>
  );
}
