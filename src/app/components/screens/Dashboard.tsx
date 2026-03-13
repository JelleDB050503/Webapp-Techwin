import { useState } from 'react';
import { useNavigate } from 'react-router';
import {
  MapPin,
  Phone,
  ChevronRight,
  Building2,
  Hammer,
  Search,
  ClipboardList,
} from 'lucide-react';
import { Layout } from '../Layout';
import { useAppContext } from '../../context/AppContext';
import { Worksite, ProjectType, WorksiteStatus } from '../../data/mockData';

const TODAY = '2026-03-13';
const TOMORROW = '2026-03-14';

type FilterType = 'Today' | 'Tomorrow' | 'Upcoming' | 'All';

const PROJECT_TYPE_CONFIG: Record<ProjectType, { label: string; color: string; bg: string }> = {
  'New Build': { label: 'New Build', color: 'text-blue-700', bg: 'bg-blue-100' },
  Renovation: { label: 'Renovation', color: 'text-amber-700', bg: 'bg-amber-100' },
  Inspection: { label: 'Inspection', color: 'text-purple-700', bg: 'bg-purple-100' },
};

const STATUS_CONFIG: Record<WorksiteStatus, { color: string; bg: string; dot: string }> = {
  'In Progress': { color: 'text-green-700', bg: 'bg-green-100', dot: 'bg-green-500' },
  Scheduled: { color: 'text-slate-600', bg: 'bg-slate-100', dot: 'bg-slate-400' },
  Completed: { color: 'text-emerald-700', bg: 'bg-emerald-100', dot: 'bg-emerald-500' },
};

function getProjectIcon(type: ProjectType) {
  switch (type) {
    case 'New Build': return Building2;
    case 'Renovation': return Hammer;
    case 'Inspection': return ClipboardList;
  }
}

function WorksiteCard({ worksite, onClick }: { worksite: Worksite; onClick: () => void }) {
  const typeConfig = PROJECT_TYPE_CONFIG[worksite.projectType];
  const statusConfig = STATUS_CONFIG[worksite.status];
  const ProjectIcon = getProjectIcon(worksite.projectType);

  const totalItems = worksite.items.length;
  const installedItems = worksite.items.filter((i) => i.status === 'Installed').length;
  const issueItems = worksite.items.filter((i) => i.status === 'Issue').length;

  return (
    <button
      onClick={onClick}
      className="w-full bg-white rounded-2xl shadow-sm border border-slate-100 p-4 text-left active:scale-98 transition-all hover:shadow-md hover:border-blue-200 group"
    >
      <div className="flex items-start gap-4">
        {/* Icon */}
        <div className="w-12 h-12 rounded-xl bg-[#1b3a6b]/8 flex items-center justify-center flex-shrink-0">
          <ProjectIcon size={22} className="text-[#1b3a6b]" />
        </div>

        <div className="flex-1 min-w-0">
          {/* Address */}
          <div className="flex items-start justify-between gap-2">
            <div>
              <h3 className="text-slate-800 truncate">{worksite.address}</h3>
              <div className="flex items-center gap-1 mt-0.5">
                <MapPin size={12} className="text-slate-400 flex-shrink-0" />
                <span className="text-slate-500 text-sm">
                  {worksite.postalCode} {worksite.city}
                </span>
              </div>
            </div>
            <ChevronRight
              size={18}
              className="text-slate-300 group-hover:text-slate-500 mt-1 flex-shrink-0 transition-colors"
            />
          </div>

          {/* Contact */}
          <div className="flex items-center gap-1 mt-2">
            <Phone size={12} className="text-slate-400 flex-shrink-0" />
            <span className="text-slate-500 text-sm">{worksite.contactPerson}</span>
          </div>

          {/* Badges row */}
          <div className="flex items-center gap-2 mt-3 flex-wrap">
            <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${typeConfig.bg} ${typeConfig.color}`}>
              {typeConfig.label}
            </span>
            <span
              className={`text-xs px-2 py-0.5 rounded-full font-medium flex items-center gap-1 ${statusConfig.bg} ${statusConfig.color}`}
            >
              <span className={`w-1.5 h-1.5 rounded-full ${statusConfig.dot}`} />
              {worksite.status}
            </span>
          </div>

          {/* Progress */}
          <div className="mt-3 flex items-center gap-3">
            <div className="flex-1">
              <div className="flex items-center justify-between mb-1">
                <span className="text-xs text-slate-400">Progress</span>
                <span className="text-xs text-slate-600 font-medium">
                  {installedItems}/{totalItems} items
                </span>
              </div>
              <div className="h-1.5 bg-slate-100 rounded-full overflow-hidden">
                <div
                  className="h-full bg-green-500 rounded-full transition-all"
                  style={{ width: `${totalItems > 0 ? (installedItems / totalItems) * 100 : 0}%` }}
                />
              </div>
            </div>
            {issueItems > 0 && (
              <span className="text-xs text-red-600 bg-red-50 px-2 py-0.5 rounded-full font-medium">
                {issueItems} issue{issueItems > 1 ? 's' : ''}
              </span>
            )}
          </div>
        </div>
      </div>

      {/* Crew */}
      <div className="flex items-center gap-2 mt-3 pt-3 border-t border-slate-100">
        <div className="flex -space-x-2">
          {worksite.crew.slice(0, 3).map((member, i) => (
            <div
              key={i}
              className="w-7 h-7 rounded-full bg-[#1b3a6b] border-2 border-white flex items-center justify-center"
            >
              <span className="text-white text-xs font-medium">
                {member.split(' ').map((n) => n[0]).join('')}
              </span>
            </div>
          ))}
        </div>
        <span className="text-xs text-slate-500">{worksite.crew.join(', ')}</span>
      </div>
    </button>
  );
}

export function Dashboard() {
  const navigate = useNavigate();
  const { worksites, currentUser } = useAppContext();
  const [activeFilter, setActiveFilter] = useState<FilterType>('Today');
  const [searchQuery, setSearchQuery] = useState('');

  const filteredWorksites = worksites.filter((ws) => {
    const matchesFilter =
      activeFilter === 'All' ||
      (activeFilter === 'Today' && ws.date === TODAY) ||
      (activeFilter === 'Tomorrow' && ws.date === TOMORROW) ||
      (activeFilter === 'Upcoming' && ws.date > TOMORROW);

    const matchesSearch =
      !searchQuery ||
      ws.address.toLowerCase().includes(searchQuery.toLowerCase()) ||
      ws.city.toLowerCase().includes(searchQuery.toLowerCase()) ||
      ws.contactPerson.toLowerCase().includes(searchQuery.toLowerCase());

    return matchesFilter && matchesSearch;
  });

  const counts: Record<FilterType, number> = {
    Today: worksites.filter((ws) => ws.date === TODAY).length,
    Tomorrow: worksites.filter((ws) => ws.date === TOMORROW).length,
    Upcoming: worksites.filter((ws) => ws.date > TOMORROW).length,
    All: worksites.length,
  };

  const FILTERS: FilterType[] = ['Today', 'Tomorrow', 'Upcoming', 'All'];

  return (
    <Layout title="My Worksites" showBack={false}>
      {/* Date & greeting */}
      <div className="mb-4">
        <p className="text-slate-500 text-sm">
          Friday, 13 March 2026
        </p>
        <h2 className="text-slate-800 mt-0.5">
          Good morning, {currentUser?.name?.split(' ')[0]} 👷
        </h2>
      </div>

      {/* Search bar */}
      <div className="relative mb-4">
        <Search size={18} className="absolute left-3.5 top-1/2 -translate-y-1/2 text-slate-400" />
        <input
          type="text"
          placeholder="Search worksites, address, contact..."
          value={searchQuery}
          onChange={(e) => setSearchQuery(e.target.value)}
          className="w-full h-12 pl-10 pr-4 bg-white rounded-xl border border-slate-200 text-slate-700 placeholder-slate-400 focus:outline-none focus:border-[#1b3a6b]"
        />
      </div>

      {/* Filter tabs */}
      <div className="flex gap-2 mb-5 overflow-x-auto pb-1">
        {FILTERS.map((f) => (
          <button
            key={f}
            onClick={() => setActiveFilter(f)}
            className={`flex-shrink-0 h-10 px-4 rounded-xl text-sm font-medium transition-all ${
              activeFilter === f
                ? 'bg-[#1b3a6b] text-white shadow-md'
                : 'bg-white text-slate-600 border border-slate-200 hover:border-slate-300'
            }`}
          >
            {f}
            {counts[f] > 0 && (
              <span
                className={`ml-1.5 text-xs px-1.5 py-0.5 rounded-full ${
                  activeFilter === f
                    ? 'bg-white/20 text-white'
                    : 'bg-slate-100 text-slate-500'
                }`}
              >
                {counts[f]}
              </span>
            )}
          </button>
        ))}
      </div>

      {/* Stats row */}
      <div className="grid grid-cols-3 gap-3 mb-5">
        <div className="bg-white rounded-xl p-3 text-center border border-slate-100">
          <p className="text-2xl font-bold text-[#1b3a6b]">
            {worksites.filter((ws) => ws.status === 'In Progress').length}
          </p>
          <p className="text-xs text-slate-500 mt-0.5">In Progress</p>
        </div>
        <div className="bg-white rounded-xl p-3 text-center border border-slate-100">
          <p className="text-2xl font-bold text-green-600">
            {worksites.filter((ws) => ws.status === 'Completed').length}
          </p>
          <p className="text-xs text-slate-500 mt-0.5">Completed</p>
        </div>
        <div className="bg-white rounded-xl p-3 text-center border border-slate-100">
          <p className="text-2xl font-bold text-amber-500">
            {worksites.reduce((acc, ws) => acc + ws.items.filter((i) => i.status === 'Issue').length, 0)}
          </p>
          <p className="text-xs text-slate-500 mt-0.5">Open Issues</p>
        </div>
      </div>

      {/* Worksite list */}
      <div className="space-y-3">
        {filteredWorksites.length === 0 ? (
          <div className="bg-white rounded-2xl p-10 text-center border border-slate-100">
            <Building2 size={40} className="text-slate-200 mx-auto mb-3" />
            <p className="text-slate-500">No worksites found</p>
            <p className="text-slate-400 text-sm mt-1">
              Try changing your filter or search query
            </p>
          </div>
        ) : (
          filteredWorksites.map((ws) => (
            <WorksiteCard
              key={ws.id}
              worksite={ws}
              onClick={() => navigate(`/worksite/${ws.id}`)}
            />
          ))
        )}
      </div>
    </Layout>
  );
}
