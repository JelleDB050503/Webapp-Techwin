import { useState } from 'react';
import { useNavigate, useParams } from 'react-router';
import {
  MapPin,
  Phone,
  Users,
  Package,
  FileText,
  AlertCircle,
  CheckCircle2,
  Clock,
  ChevronRight,
  Plus,
  Trash2,
  PenLine,
  ClipboardCheck,
  Barcode,
  Navigation,
} from 'lucide-react';
import { Layout } from '../Layout';
import { useAppContext } from '../../context/AppContext';
import { InstallationItem, Note, Material, ARTICLES } from '../../data/mockData';

type TabId = 'items' | 'notes' | 'materials' | 'followup';

function ItemStatusBadge({ status }: { status: InstallationItem['status'] }) {
  if (status === 'Installed')
    return (
      <span className="flex items-center gap-1 text-xs bg-green-100 text-green-700 px-2 py-0.5 rounded-full font-medium">
        <CheckCircle2 size={11} /> Installed
      </span>
    );
  if (status === 'Issue')
    return (
      <span className="flex items-center gap-1 text-xs bg-red-100 text-red-700 px-2 py-0.5 rounded-full font-medium">
        <AlertCircle size={11} /> Issue
      </span>
    );
  return (
    <span className="flex items-center gap-1 text-xs bg-slate-100 text-slate-600 px-2 py-0.5 rounded-full font-medium">
      <Clock size={11} /> Pending
    </span>
  );
}

function ItemsTab({
  items,
  worksiteId,
}: {
  items: InstallationItem[];
  worksiteId: string;
}) {
  const navigate = useNavigate();
  const [floorFilter, setFloorFilter] = useState('All');

  const floors = ['All', ...Array.from(new Set(items.map((i) => i.floor)))];

  const filtered =
    floorFilter === 'All' ? items : items.filter((i) => i.floor === floorFilter);

  return (
    <div>
      {/* Floor filter */}
      <div className="flex gap-2 overflow-x-auto pb-2 mb-4">
        {floors.map((floor) => (
          <button
            key={floor}
            onClick={() => setFloorFilter(floor)}
            className={`flex-shrink-0 h-9 px-3 rounded-lg text-sm font-medium transition-all ${
              floorFilter === floor
                ? 'bg-[#1b3a6b] text-white'
                : 'bg-white text-slate-600 border border-slate-200'
            }`}
          >
            {floor}
          </button>
        ))}
      </div>

      {/* Stats */}
      <div className="grid grid-cols-3 gap-2 mb-4">
        <div className="bg-green-50 rounded-xl p-3 text-center">
          <p className="font-bold text-green-700">{items.filter((i) => i.status === 'Installed').length}</p>
          <p className="text-xs text-green-600">Installed</p>
        </div>
        <div className="bg-slate-50 rounded-xl p-3 text-center">
          <p className="font-bold text-slate-600">{items.filter((i) => i.status === 'Pending').length}</p>
          <p className="text-xs text-slate-500">Pending</p>
        </div>
        <div className="bg-red-50 rounded-xl p-3 text-center">
          <p className="font-bold text-red-600">{items.filter((i) => i.status === 'Issue').length}</p>
          <p className="text-xs text-red-500">Issues</p>
        </div>
      </div>

      {/* Items list */}
      <div className="space-y-2">
        {filtered.map((item) => (
          <button
            key={item.id}
            onClick={() => navigate(`/worksite/${worksiteId}/items/${item.id}`)}
            className="w-full bg-white rounded-xl border border-slate-100 p-4 text-left active:scale-98 transition-all hover:border-blue-200 group"
          >
            <div className="flex items-center gap-3">
              <div
                className={`w-10 h-10 rounded-lg flex items-center justify-center flex-shrink-0 ${
                  item.status === 'Installed'
                    ? 'bg-green-100'
                    : item.status === 'Issue'
                    ? 'bg-red-100'
                    : 'bg-slate-100'
                }`}
              >
                <Package
                  size={18}
                  className={
                    item.status === 'Installed'
                      ? 'text-green-600'
                      : item.status === 'Issue'
                      ? 'text-red-600'
                      : 'text-slate-500'
                  }
                />
              </div>
              <div className="flex-1 min-w-0">
                <div className="flex items-center justify-between gap-2">
                  <span className="font-medium text-slate-800 text-sm truncate">
                    {item.description}
                  </span>
                  <ChevronRight size={16} className="text-slate-300 flex-shrink-0 group-hover:text-slate-500" />
                </div>
                <div className="flex items-center gap-2 mt-1">
                  <span className="text-xs text-slate-500">{item.floor}</span>
                  <span className="text-slate-300">·</span>
                  <span className="text-xs text-slate-500">{item.location}</span>
                  <span className="text-slate-300">·</span>
                  <span className="text-xs text-slate-500">qty: {item.quantity}</span>
                </div>
              </div>
            </div>
            <div className="flex items-center justify-between mt-2 pt-2 border-t border-slate-50">
              <ItemStatusBadge status={item.status} />
              {item.photos.length > 0 && (
                <span className="text-xs text-slate-400">{item.photos.length} photo{item.photos.length > 1 ? 's' : ''}</span>
              )}
            </div>
          </button>
        ))}
      </div>
    </div>
  );
}

function NotesTab({
  notes,
  worksiteId,
}: {
  notes: Note[];
  worksiteId: string;
}) {
  const { addNote, currentUser } = useAppContext();
  const [newNote, setNewNote] = useState('');
  const [isFollowUp, setIsFollowUp] = useState(false);
  const [assignedTo, setAssignedTo] = useState('');

  const handleAdd = () => {
    if (!newNote.trim()) return;
    addNote(worksiteId, {
      text: newNote.trim(),
      author: currentUser?.name || 'Unknown',
      isFollowUp,
      createdAt: new Date().toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' }),
      assignedTo: isFollowUp ? assignedTo || 'Team Leader' : undefined,
    });
    setNewNote('');
    setIsFollowUp(false);
    setAssignedTo('');
  };

  return (
    <div>
      {/* Add note form */}
      <div className="bg-white rounded-xl border border-slate-200 p-4 mb-4">
        <h3 className="text-slate-700 mb-3 flex items-center gap-2">
          <PenLine size={16} className="text-[#1b3a6b]" />
          Add remark
        </h3>
        <textarea
          value={newNote}
          onChange={(e) => setNewNote(e.target.value)}
          placeholder="Enter remark or observation..."
          rows={3}
          className="w-full border border-slate-200 rounded-xl p-3 text-slate-700 text-sm placeholder-slate-400 focus:outline-none focus:border-[#1b3a6b] resize-none"
        />
        <div className="flex items-center gap-3 mt-3">
          <label className="flex items-center gap-2 cursor-pointer flex-1">
            <div
              onClick={() => setIsFollowUp(!isFollowUp)}
              className={`w-5 h-5 rounded border-2 flex items-center justify-center flex-shrink-0 transition-colors ${
                isFollowUp ? 'bg-orange-500 border-orange-500' : 'border-slate-300'
              }`}
            >
              {isFollowUp && (
                <svg viewBox="0 0 12 12" className="w-3 h-3 fill-none">
                  <path d="M2 6l3 3 5-5" stroke="white" strokeWidth="1.5" strokeLinecap="round" />
                </svg>
              )}
            </div>
            <span className="text-sm text-slate-600">Follow-up action</span>
          </label>
          {isFollowUp && (
            <select
              value={assignedTo}
              onChange={(e) => setAssignedTo(e.target.value)}
              className="border border-slate-200 rounded-lg px-2 py-1 text-sm text-slate-600 focus:outline-none"
            >
              <option value="">Assign to...</option>
              <option>Team Leader</option>
              <option>Backoffice</option>
              <option>Project Manager</option>
            </select>
          )}
        </div>
        <button
          onClick={handleAdd}
          disabled={!newNote.trim()}
          className="w-full mt-3 h-11 rounded-xl bg-[#1b3a6b] text-white text-sm font-medium disabled:opacity-40 active:scale-98 transition-all"
        >
          Save Remark
        </button>
      </div>

      {/* Notes list */}
      <div className="space-y-2">
        {notes.length === 0 ? (
          <div className="bg-white rounded-xl p-8 text-center border border-slate-100">
            <FileText size={32} className="text-slate-200 mx-auto mb-2" />
            <p className="text-slate-400 text-sm">No remarks yet</p>
          </div>
        ) : (
          notes.map((note) => (
            <div
              key={note.id}
              className={`bg-white rounded-xl border p-4 ${
                note.isFollowUp ? 'border-orange-200 bg-orange-50/30' : 'border-slate-100'
              }`}
            >
              <div className="flex items-start gap-2">
                {note.isFollowUp && (
                  <AlertCircle size={16} className="text-orange-500 mt-0.5 flex-shrink-0" />
                )}
                <div className="flex-1">
                  <p className="text-slate-700 text-sm">{note.text}</p>
                  <div className="flex items-center gap-2 mt-2">
                    <span className="text-xs text-slate-400">{note.author}</span>
                    <span className="text-slate-300">·</span>
                    <span className="text-xs text-slate-400">{note.createdAt}</span>
                    {note.isFollowUp && note.assignedTo && (
                      <>
                        <span className="text-slate-300">·</span>
                        <span className="text-xs text-orange-600 bg-orange-100 px-1.5 py-0.5 rounded-full">
                          → {note.assignedTo}
                        </span>
                      </>
                    )}
                  </div>
                </div>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
}

function MaterialsTab({
  materials,
  worksiteId,
}: {
  materials: Material[];
  worksiteId: string;
}) {
  const { addMaterial, removeMaterial } = useAppContext();
  const [selectedArticle, setSelectedArticle] = useState('');
  const [quantity, setQuantity] = useState('1');

  const selectedArticleData = ARTICLES.find((a) => a.code === selectedArticle);
  const totalCost = materials.reduce((acc, m) => acc + m.quantity * m.pricePerUnit, 0);

  const handleAdd = () => {
    if (!selectedArticleData) return;
    addMaterial(worksiteId, {
      articleCode: selectedArticleData.code,
      name: selectedArticleData.name,
      quantity: parseInt(quantity) || 1,
      unit: selectedArticleData.unit,
      pricePerUnit: selectedArticleData.price,
    });
    setSelectedArticle('');
    setQuantity('1');
  };

  return (
    <div>
      {/* Add material form */}
      <div className="bg-white rounded-xl border border-slate-200 p-4 mb-4">
        <h3 className="text-slate-700 mb-3 flex items-center gap-2">
          <Plus size={16} className="text-[#1b3a6b]" />
          Add material
        </h3>
        <select
          value={selectedArticle}
          onChange={(e) => setSelectedArticle(e.target.value)}
          className="w-full border border-slate-200 rounded-xl p-3 text-slate-700 text-sm focus:outline-none focus:border-[#1b3a6b] mb-3"
        >
          <option value="">Select article...</option>
          {ARTICLES.map((a) => (
            <option key={a.code} value={a.code}>
              [{a.code}] {a.name} — €{a.price.toFixed(2)}/{a.unit}
            </option>
          ))}
        </select>
        <div className="flex gap-3">
          <div className="flex-1">
            <label className="text-xs text-slate-500 mb-1 block">Quantity</label>
            <input
              type="number"
              min="1"
              value={quantity}
              onChange={(e) => setQuantity(e.target.value)}
              className="w-full border border-slate-200 rounded-xl p-3 text-slate-700 text-sm focus:outline-none focus:border-[#1b3a6b]"
            />
          </div>
          {selectedArticleData && (
            <div className="flex-1">
              <label className="text-xs text-slate-500 mb-1 block">Total price</label>
              <div className="border border-slate-200 rounded-xl p-3 bg-slate-50 text-sm text-slate-700">
                €{(selectedArticleData.price * (parseInt(quantity) || 1)).toFixed(2)}
              </div>
            </div>
          )}
        </div>
        <button
          onClick={handleAdd}
          disabled={!selectedArticle}
          className="w-full mt-3 h-11 rounded-xl bg-[#1b3a6b] text-white text-sm font-medium disabled:opacity-40 active:scale-98 transition-all"
        >
          Add Material
        </button>
      </div>

      {/* Materials list */}
      {materials.length > 0 && (
        <>
          <div className="space-y-2 mb-3">
            {materials.map((m) => (
              <div
                key={m.id}
                className="bg-white rounded-xl border border-slate-100 p-4 flex items-center gap-3"
              >
                <div className="w-9 h-9 rounded-lg bg-slate-100 flex items-center justify-center flex-shrink-0">
                  <Package size={16} className="text-slate-500" />
                </div>
                <div className="flex-1 min-w-0">
                  <p className="text-slate-800 text-sm font-medium truncate">{m.name}</p>
                  <p className="text-xs text-slate-500">
                    {m.quantity} {m.unit} × €{m.pricePerUnit.toFixed(2)} ={' '}
                    <span className="font-medium text-slate-700">
                      €{(m.quantity * m.pricePerUnit).toFixed(2)}
                    </span>
                  </p>
                </div>
                <button
                  onClick={() => removeMaterial(worksiteId, m.id)}
                  className="w-8 h-8 rounded-lg flex items-center justify-center text-red-400 hover:bg-red-50 active:scale-95 transition-all"
                >
                  <Trash2 size={15} />
                </button>
              </div>
            ))}
          </div>
          <div className="bg-[#1b3a6b] rounded-xl p-3 flex items-center justify-between">
            <span className="text-blue-200 text-sm">Total materials cost</span>
            <span className="text-white font-bold">€{totalCost.toFixed(2)}</span>
          </div>
        </>
      )}
      {materials.length === 0 && (
        <div className="bg-white rounded-xl p-8 text-center border border-slate-100">
          <Package size={32} className="text-slate-200 mx-auto mb-2" />
          <p className="text-slate-400 text-sm">No materials registered yet</p>
        </div>
      )}
    </div>
  );
}

function FollowUpTab({ notes }: { notes: Note[] }) {
  const followUpNotes = notes.filter((n) => n.isFollowUp);

  return (
    <div>
      {followUpNotes.length === 0 ? (
        <div className="bg-white rounded-xl p-10 text-center border border-slate-100">
          <CheckCircle2 size={36} className="text-green-300 mx-auto mb-3" />
          <p className="text-slate-600 font-medium">All clear!</p>
          <p className="text-slate-400 text-sm mt-1">No open follow-up actions</p>
        </div>
      ) : (
        <div className="space-y-3">
          {followUpNotes.map((note) => (
            <div
              key={note.id}
              className="bg-white rounded-xl border border-orange-200 p-4"
            >
              <div className="flex items-center gap-2 mb-2">
                <AlertCircle size={16} className="text-orange-500" />
                <span className="text-orange-600 text-sm font-medium">Follow-up Required</span>
                {note.assignedTo && (
                  <span className="ml-auto text-xs text-orange-600 bg-orange-100 px-2 py-0.5 rounded-full">
                    {note.assignedTo}
                  </span>
                )}
              </div>
              <p className="text-slate-700 text-sm">{note.text}</p>
              <div className="flex items-center gap-2 mt-2">
                <span className="text-xs text-slate-400">By {note.author}</span>
                <span className="text-slate-300">·</span>
                <span className="text-xs text-slate-400">{note.createdAt}</span>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export function WorksiteDetail() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { getWorksite, updateWorksiteStatus } = useAppContext();

  const [activeTab, setActiveTab] = useState<TabId>('items');

  const worksite = getWorksite(id || '');

  if (!worksite) {
    return (
      <Layout title="Not Found">
        <div className="text-center py-20">
          <p className="text-slate-500">Worksite not found</p>
        </div>
      </Layout>
    );
  }

  const TABS: { id: TabId; label: string; icon: React.ReactNode; count?: number }[] = [
    {
      id: 'items',
      label: 'Items',
      icon: <Package size={16} />,
      count: worksite.items.length,
    },
    {
      id: 'notes',
      label: 'Notes',
      icon: <FileText size={16} />,
      count: worksite.notes.length,
    },
    {
      id: 'materials',
      label: 'Materials',
      icon: <ClipboardCheck size={16} />,
      count: worksite.materials.length,
    },
    {
      id: 'followup',
      label: 'Follow-up',
      icon: <AlertCircle size={16} />,
      count: worksite.notes.filter((n) => n.isFollowUp).length,
    },
  ];

  return (
    <Layout
      title={`${worksite.address}, ${worksite.city}`}
      showBack
      backPath="/dashboard"
    >
      {/* Worksite header card */}
      <div className="bg-white rounded-2xl border border-slate-100 p-4 mb-4 shadow-sm">
        <div className="flex items-start justify-between gap-2 mb-3">
          <div>
            <h2 className="text-slate-800">{worksite.address}</h2>
            <div className="flex items-center gap-1 mt-0.5">
              <MapPin size={13} className="text-slate-400" />
              <span className="text-slate-500 text-sm">
                {worksite.postalCode} {worksite.city}
              </span>
            </div>
          </div>
          <button
            onClick={() => {
              const url = `https://maps.google.com/?q=${encodeURIComponent(
                `${worksite.address}, ${worksite.postalCode} ${worksite.city}`
              )}`;
              window.open(url, '_blank');
            }}
            className="flex items-center gap-1.5 bg-blue-50 text-blue-600 px-3 py-1.5 rounded-lg text-sm font-medium hover:bg-blue-100 transition-colors active:scale-95"
          >
            <Navigation size={14} />
            Navigate
          </button>
        </div>

        {/* Contact */}
        <div className="flex items-center gap-3 py-2 border-t border-slate-100">
          <div className="w-9 h-9 rounded-full bg-[#1b3a6b]/10 flex items-center justify-center">
            <Phone size={15} className="text-[#1b3a6b]" />
          </div>
          <div>
            <p className="text-slate-800 text-sm font-medium">{worksite.contactPerson}</p>
            <p className="text-slate-500 text-xs">{worksite.contactPhone}</p>
          </div>
          <a
            href={`tel:${worksite.contactPhone}`}
            className="ml-auto bg-green-50 text-green-600 px-3 py-1.5 rounded-lg text-sm font-medium"
          >
            Call
          </a>
        </div>

        {/* Crew */}
        <div className="flex items-center gap-2 py-2 border-t border-slate-100">
          <div className="w-9 h-9 rounded-full bg-[#1b3a6b]/10 flex items-center justify-center">
            <Users size={15} className="text-[#1b3a6b]" />
          </div>
          <div className="flex-1">
            <p className="text-slate-600 text-xs mb-1">Crew on site</p>
            <div className="flex items-center gap-1.5">
              {worksite.crew.map((member, i) => (
                <span
                  key={i}
                  className="text-xs bg-slate-100 text-slate-600 px-2 py-0.5 rounded-full"
                >
                  {member.split(' ')[0]} {member.split(' ')[1]?.[0]}.
                </span>
              ))}
            </div>
          </div>
        </div>

        {/* Barcode scan + status */}
        <div className="flex items-center gap-3 pt-2 border-t border-slate-100">
          <button className="flex items-center gap-1.5 text-sm text-slate-500 bg-slate-50 px-3 py-2 rounded-lg border border-slate-200 hover:bg-slate-100 transition-colors">
            <Barcode size={16} />
            Scan barcode
          </button>
          {worksite.status !== 'Completed' && (
            <button
              onClick={() => updateWorksiteStatus(worksite.id, 'In Progress')}
              className={`ml-auto text-sm px-3 py-2 rounded-lg font-medium transition-colors ${
                worksite.status === 'In Progress'
                  ? 'bg-green-100 text-green-700'
                  : 'bg-slate-100 text-slate-600 hover:bg-green-50 hover:text-green-600'
              }`}
            >
              {worksite.status === 'In Progress' ? '● In Progress' : 'Start Work'}
            </button>
          )}
          {worksite.status === 'Completed' && (
            <span className="ml-auto text-sm px-3 py-2 rounded-lg bg-emerald-100 text-emerald-700 font-medium">
              ✓ Completed
            </span>
          )}
        </div>
      </div>

      {/* Tabs */}
      <div className="flex gap-1 bg-slate-200/60 rounded-xl p-1 mb-4">
        {TABS.map((tab) => (
          <button
            key={tab.id}
            onClick={() => setActiveTab(tab.id)}
            className={`flex-1 flex items-center justify-center gap-1.5 h-10 rounded-lg text-sm font-medium transition-all ${
              activeTab === tab.id
                ? 'bg-white text-[#1b3a6b] shadow-sm'
                : 'text-slate-500 hover:text-slate-700'
            }`}
          >
            {tab.icon}
            <span className="hidden sm:inline">{tab.label}</span>
            {tab.count !== undefined && tab.count > 0 && (
              <span
                className={`text-xs px-1.5 py-0.5 rounded-full ${
                  activeTab === tab.id
                    ? 'bg-[#1b3a6b]/10 text-[#1b3a6b]'
                    : 'bg-slate-200 text-slate-500'
                }`}
              >
                {tab.count}
              </span>
            )}
          </button>
        ))}
      </div>

      {/* Tab content */}
      <div className="mb-4">
        {activeTab === 'items' && (
          <ItemsTab items={worksite.items} worksiteId={worksite.id} />
        )}
        {activeTab === 'notes' && (
          <NotesTab notes={worksite.notes} worksiteId={worksite.id} />
        )}
        {activeTab === 'materials' && (
          <MaterialsTab materials={worksite.materials} worksiteId={worksite.id} />
        )}
        {activeTab === 'followup' && <FollowUpTab notes={worksite.notes} />}
      </div>

      {/* Bottom action buttons */}
      <div className="grid grid-cols-2 gap-3 mt-6 pb-4">
        <button
          onClick={() => navigate(`/worksite/${worksite.id}/signature`)}
          className="h-14 rounded-2xl bg-[#1b3a6b] text-white flex items-center justify-center gap-2 font-medium shadow-md active:scale-98 transition-all"
        >
          <PenLine size={18} />
          Customer Signature
        </button>
        <button
          onClick={() => navigate(`/worksite/${worksite.id}/report`)}
          className="h-14 rounded-2xl bg-orange-500 text-white flex items-center justify-center gap-2 font-medium shadow-md active:scale-98 transition-all"
        >
          <FileText size={18} />
          View Report
        </button>
      </div>
    </Layout>
  );
}
