import { useState } from 'react';
import { useNavigate } from 'react-router';
import { Delete, HardHat } from 'lucide-react';
import { useAppContext } from '../../context/AppContext';
import { USERS, User } from '../../data/mockData';

export function LoginScreen() {
  const navigate = useNavigate();
  const { setCurrentUser } = useAppContext();

  const [selectedUser, setSelectedUser] = useState<User | null>(null);
  const [pin, setPin] = useState('');
  const [error, setError] = useState('');
  const [rememberDevice, setRememberDevice] = useState(false);

  const handleUserSelect = (user: User) => {
    setSelectedUser(user);
    setPin('');
    setError('');
  };

  const handlePinPress = (digit: string) => {
    if (pin.length < 4) {
      setPin((prev) => prev + digit);
      setError('');
    }
  };

  const handleDelete = () => {
    setPin((prev) => prev.slice(0, -1));
    setError('');
  };

  const handleLogin = () => {
    if (!selectedUser) {
      setError('Please select a user first');
      return;
    }
    if (pin.length < 4) {
      setError('Enter your 4-digit PIN');
      return;
    }
    if (pin !== selectedUser.pin) {
      setError('Incorrect PIN. Try again.');
      setPin('');
      return;
    }
    setCurrentUser(selectedUser);
    navigate('/role');
  };

  const PIN_KEYS = [
    ['1', '2', '3'],
    ['4', '5', '6'],
    ['7', '8', '9'],
    ['', '0', 'del'],
  ];

  return (
    <div className="min-h-screen bg-[#1b3a6b] flex items-center justify-center p-4">
      <div className="w-full max-w-2xl">
        {/* App branding */}
        <div className="text-center mb-8">
          <div className="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-orange-500 shadow-lg mb-3">
            <HardHat size={32} className="text-white" />
          </div>
          <h1 className="text-white text-3xl font-bold">BuildTrack</h1>
          <p className="text-blue-300 mt-1">Construction Site Registration</p>
        </div>

        <div className="bg-white rounded-3xl shadow-2xl overflow-hidden">
          {/* User selection */}
          <div className="p-6 border-b border-slate-100">
            <p className="text-slate-500 text-sm mb-3">Select your account</p>
            <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
              {USERS.map((user) => (
                <button
                  key={user.id}
                  onClick={() => handleUserSelect(user)}
                  className={`flex flex-col items-center gap-2 p-4 rounded-2xl border-2 transition-all active:scale-95 ${
                    selectedUser?.id === user.id
                      ? 'border-[#1b3a6b] bg-[#1b3a6b]/5'
                      : 'border-slate-200 hover:border-slate-300 bg-white'
                  }`}
                >
                  <div
                    className={`w-12 h-12 rounded-full flex items-center justify-center text-sm font-bold shadow-sm ${
                      selectedUser?.id === user.id
                        ? 'bg-[#1b3a6b] text-white'
                        : 'bg-slate-100 text-slate-600'
                    }`}
                  >
                    {user.initials}
                  </div>
                  <span
                    className={`text-xs text-center leading-tight ${
                      selectedUser?.id === user.id
                        ? 'text-[#1b3a6b] font-semibold'
                        : 'text-slate-600'
                    }`}
                  >
                    {user.name}
                  </span>
                </button>
              ))}
            </div>
          </div>

          {/* PIN section */}
          <div className="p-6">
            {selectedUser ? (
              <>
                <p className="text-center text-slate-500 text-sm mb-4">
                  Enter PIN for{' '}
                  <span className="font-semibold text-slate-700">
                    {selectedUser.name}
                  </span>
                  <span className="text-xs text-slate-400 block mt-0.5">(Hint: 1234)</span>
                </p>

                {/* PIN dots */}
                <div className="flex justify-center gap-4 mb-6">
                  {[0, 1, 2, 3].map((i) => (
                    <div
                      key={i}
                      className={`w-4 h-4 rounded-full transition-all ${
                        i < pin.length
                          ? 'bg-[#1b3a6b] scale-110'
                          : 'bg-slate-200'
                      }`}
                    />
                  ))}
                </div>

                {/* Error message */}
                {error && (
                  <p className="text-center text-red-500 text-sm mb-4">{error}</p>
                )}

                {/* PIN Keypad */}
                <div className="max-w-xs mx-auto">
                  {PIN_KEYS.map((row, rowIdx) => (
                    <div key={rowIdx} className="grid grid-cols-3 gap-3 mb-3">
                      {row.map((key, keyIdx) => {
                        if (key === '') {
                          return <div key={keyIdx} />;
                        }
                        if (key === 'del') {
                          return (
                            <button
                              key={keyIdx}
                              onClick={handleDelete}
                              className="h-14 rounded-2xl bg-slate-100 flex items-center justify-center text-slate-600 active:bg-slate-200 transition-colors"
                            >
                              <Delete size={20} />
                            </button>
                          );
                        }
                        return (
                          <button
                            key={keyIdx}
                            onClick={() => handlePinPress(key)}
                            className="h-14 rounded-2xl bg-slate-100 text-slate-800 text-xl font-semibold active:bg-slate-200 transition-colors hover:bg-slate-150"
                          >
                            {key}
                          </button>
                        );
                      })}
                    </div>
                  ))}
                </div>

                {/* Login button */}
                <button
                  onClick={handleLogin}
                  className={`w-full mt-4 h-14 rounded-2xl text-white font-semibold text-lg transition-all active:scale-98 ${
                    pin.length === 4
                      ? 'bg-orange-500 shadow-lg shadow-orange-200'
                      : 'bg-slate-300'
                  }`}
                >
                  Sign In
                </button>

                {/* Remember device */}
                <label className="flex items-center justify-center gap-2 mt-4 cursor-pointer">
                  <div
                    onClick={() => setRememberDevice(!rememberDevice)}
                    className={`w-5 h-5 rounded border-2 flex items-center justify-center transition-colors ${
                      rememberDevice
                        ? 'bg-[#1b3a6b] border-[#1b3a6b]'
                        : 'border-slate-300'
                    }`}
                  >
                    {rememberDevice && (
                      <svg viewBox="0 0 12 12" className="w-3 h-3 text-white fill-current">
                        <path d="M2 6l3 3 5-5" stroke="white" strokeWidth="1.5" fill="none" strokeLinecap="round" />
                      </svg>
                    )}
                  </div>
                  <span className="text-sm text-slate-500">Remember this device</span>
                </label>
              </>
            ) : (
              <div className="text-center py-6">
                <p className="text-slate-400">← Select a user above to continue</p>
              </div>
            )}
          </div>
        </div>

        <p className="text-center text-blue-300/60 text-xs mt-6">
          BuildTrack v2.4 • © 2026 ConstructionPro
        </p>
      </div>
    </div>
  );
}
