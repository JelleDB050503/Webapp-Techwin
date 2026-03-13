import { useNavigate } from 'react-router';
import { Wrench, Users, Briefcase, ChevronRight } from 'lucide-react';
import { useAppContext } from '../../context/AppContext';

const ROLES = [
  {
    id: 'Installer',
    label: 'Installer',
    description: 'Register installations, photos & remarks on-site',
    icon: Wrench,
    color: 'bg-orange-500',
    lightColor: 'bg-orange-50',
    textColor: 'text-orange-600',
    borderColor: 'border-orange-200',
  },
  {
    id: 'Team Leader',
    label: 'Team Leader',
    description: 'Oversee crew, assign tasks and manage work orders',
    icon: Users,
    color: 'bg-[#1b3a6b]',
    lightColor: 'bg-blue-50',
    textColor: 'text-[#1b3a6b]',
    borderColor: 'border-blue-200',
  },
  {
    id: 'Backoffice',
    label: 'Backoffice',
    description: 'Manage projects, reports and follow-up actions',
    icon: Briefcase,
    color: 'bg-slate-600',
    lightColor: 'bg-slate-50',
    textColor: 'text-slate-600',
    borderColor: 'border-slate-200',
  },
];

export function RoleSelection() {
  const navigate = useNavigate();
  const { currentUser, setCurrentRole } = useAppContext();

  const handleRoleSelect = (roleId: string) => {
    setCurrentRole(roleId);
    navigate('/dashboard');
  };

  return (
    <div className="min-h-screen bg-[#1b3a6b] flex items-center justify-center p-4">
      <div className="w-full max-w-2xl">
        {/* Header */}
        <div className="text-center mb-8">
          <div className="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-orange-500 shadow-lg mb-3">
            <span className="text-white text-2xl font-bold">BT</span>
          </div>
          <h1 className="text-white text-2xl font-bold">
            Welcome, {currentUser?.name?.split(' ')[0]}
          </h1>
          <p className="text-blue-300 mt-1">Select your role to continue</p>
        </div>

        <div className="space-y-4">
          {ROLES.map((role) => {
            const Icon = role.icon;
            return (
              <button
                key={role.id}
                onClick={() => handleRoleSelect(role.id)}
                className="w-full bg-white rounded-2xl p-5 flex items-center gap-5 shadow-lg active:scale-98 transition-all group hover:shadow-xl border-2 border-transparent hover:border-blue-100"
              >
                <div
                  className={`w-16 h-16 rounded-2xl ${role.color} flex items-center justify-center flex-shrink-0 shadow-md group-hover:scale-105 transition-transform`}
                >
                  <Icon size={30} className="text-white" />
                </div>
                <div className="flex-1 text-left">
                  <h2 className="text-slate-800">{role.label}</h2>
                  <p className="text-slate-500 text-sm mt-0.5">{role.description}</p>
                </div>
                <ChevronRight size={20} className="text-slate-400 group-hover:text-slate-600 transition-colors" />
              </button>
            );
          })}
        </div>

        <button
          onClick={() => navigate('/')}
          className="w-full mt-6 py-3 text-blue-300 text-sm hover:text-white transition-colors"
        >
          ← Back to login
        </button>
      </div>
    </div>
  );
}
