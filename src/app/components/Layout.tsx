import { ReactNode } from 'react';
import { useNavigate } from 'react-router';
import { ChevronLeft, MapPin, Wifi, WifiOff } from 'lucide-react';
import { useAppContext } from '../context/AppContext';

interface LayoutProps {
  children: ReactNode;
  title?: string;
  showBack?: boolean;
  backPath?: string;
  rightSlot?: ReactNode;
  noPadding?: boolean;
}

export function Layout({
  children,
  title,
  showBack = true,
  backPath,
  rightSlot,
  noPadding = false,
}: LayoutProps) {
  const navigate = useNavigate();
  const { currentUser, currentRole } = useAppContext();

  const handleBack = () => {
    if (backPath) navigate(backPath);
    else navigate(-1);
  };

  return (
    <div className="min-h-screen flex flex-col bg-slate-100">
      {/* Header */}
      <header className="bg-[#1b3a6b] text-white shadow-lg flex-shrink-0">
        <div className="flex items-center justify-between px-4 py-3">
          <div className="flex items-center gap-3">
            {showBack && (
              <button
                onClick={handleBack}
                className="flex items-center justify-center w-10 h-10 rounded-xl bg-white/10 active:bg-white/20 transition-colors"
              >
                <ChevronLeft size={24} />
              </button>
            )}
            {title && (
              <div>
                <h1 className="text-white leading-tight">{title}</h1>
              </div>
            )}
            {!title && (
              <div className="flex items-center gap-2">
                <div className="w-8 h-8 rounded-lg bg-orange-500 flex items-center justify-center">
                  <span className="text-white text-xs font-bold">BT</span>
                </div>
                <span className="text-white font-semibold">BuildTrack</span>
              </div>
            )}
          </div>

          <div className="flex items-center gap-3">
            {rightSlot}

            {/* GPS indicator */}
            <div className="flex items-center gap-1 bg-white/10 rounded-lg px-2 py-1">
              <MapPin size={14} className="text-green-400" />
              <span className="text-xs text-green-400">GPS</span>
            </div>

            {/* Online status */}
            <div className="flex items-center gap-1 bg-white/10 rounded-lg px-2 py-1">
              <Wifi size={14} className="text-green-400" />
              <span className="text-xs text-green-400">Online</span>
            </div>

            {/* User avatar */}
            {currentUser && (
              <div className="w-9 h-9 rounded-full bg-orange-500 flex items-center justify-center">
                <span className="text-white text-xs font-semibold">
                  {currentUser.initials}
                </span>
              </div>
            )}
          </div>
        </div>

        {/* Sub-header bar */}
        {currentUser && currentRole && (
          <div className="bg-[#152d55] px-4 py-1.5 flex items-center justify-between">
            <span className="text-blue-200 text-xs">
              {currentUser.name}
            </span>
            <span className="text-blue-300 text-xs bg-white/10 px-2 py-0.5 rounded-full">
              {currentRole}
            </span>
          </div>
        )}
      </header>

      {/* Content */}
      <main className={`flex-1 ${noPadding ? '' : 'p-4'} overflow-auto`}>
        {children}
      </main>
    </div>
  );
}
