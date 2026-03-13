import React, { createContext, useContext, useState } from 'react';
import {
  User,
  Worksite,
  WORKSITES,
  InstallationItem,
  Note,
  Material,
} from '../data/mockData';

interface AppContextType {
  currentUser: User | null;
  currentRole: string | null;
  worksites: Worksite[];
  setCurrentUser: (user: User | null) => void;
  setCurrentRole: (role: string | null) => void;
  getWorksite: (id: string) => Worksite | undefined;
  updateItemStatus: (
    worksiteId: string,
    itemId: string,
    status: InstallationItem['status'],
    remark?: string,
    photos?: string[]
  ) => void;
  addNote: (worksiteId: string, note: Omit<Note, 'id'>) => void;
  addMaterial: (worksiteId: string, material: Omit<Material, 'id'>) => void;
  removeMaterial: (worksiteId: string, materialId: string) => void;
  saveSignature: (worksiteId: string, customerName: string, signatureData: string) => void;
  updateWorksiteStatus: (worksiteId: string, status: Worksite['status']) => void;
}

const AppContext = createContext<AppContextType | undefined>(undefined);

export function AppProvider({ children }: { children: React.ReactNode }) {
  const [currentUser, setCurrentUser] = useState<User | null>(null);
  const [currentRole, setCurrentRole] = useState<string | null>(null);
  const [worksites, setWorksites] = useState<Worksite[]>(WORKSITES);

  const getWorksite = (id: string) => worksites.find((ws) => ws.id === id);

  const updateItemStatus = (
    worksiteId: string,
    itemId: string,
    status: InstallationItem['status'],
    remark?: string,
    photos?: string[]
  ) => {
    setWorksites((prev) =>
      prev.map((ws) =>
        ws.id === worksiteId
          ? {
              ...ws,
              items: ws.items.map((item) =>
                item.id === itemId
                  ? {
                      ...item,
                      status,
                      remark: remark ?? item.remark,
                      photos: photos ?? item.photos,
                    }
                  : item
              ),
            }
          : ws
      )
    );
  };

  const addNote = (worksiteId: string, note: Omit<Note, 'id'>) => {
    setWorksites((prev) =>
      prev.map((ws) =>
        ws.id === worksiteId
          ? { ...ws, notes: [...ws.notes, { ...note, id: `n-${Date.now()}` }] }
          : ws
      )
    );
  };

  const addMaterial = (worksiteId: string, material: Omit<Material, 'id'>) => {
    setWorksites((prev) =>
      prev.map((ws) =>
        ws.id === worksiteId
          ? {
              ...ws,
              materials: [
                ...ws.materials,
                { ...material, id: `m-${Date.now()}` },
              ],
            }
          : ws
      )
    );
  };

  const removeMaterial = (worksiteId: string, materialId: string) => {
    setWorksites((prev) =>
      prev.map((ws) =>
        ws.id === worksiteId
          ? { ...ws, materials: ws.materials.filter((m) => m.id !== materialId) }
          : ws
      )
    );
  };

  const saveSignature = (
    worksiteId: string,
    customerName: string,
    signatureData: string
  ) => {
    setWorksites((prev) =>
      prev.map((ws) =>
        ws.id === worksiteId
          ? { ...ws, customerName, signatureData, status: 'Completed' }
          : ws
      )
    );
  };

  const updateWorksiteStatus = (worksiteId: string, status: Worksite['status']) => {
    setWorksites((prev) =>
      prev.map((ws) => (ws.id === worksiteId ? { ...ws, status } : ws))
    );
  };

  return (
    <AppContext.Provider
      value={{
        currentUser,
        currentRole,
        worksites,
        setCurrentUser,
        setCurrentRole,
        getWorksite,
        updateItemStatus,
        addNote,
        addMaterial,
        removeMaterial,
        saveSignature,
        updateWorksiteStatus,
      }}
    >
      {children}
    </AppContext.Provider>
  );
}

export function useAppContext() {
  const ctx = useContext(AppContext);
  if (!ctx) throw new Error('useAppContext must be used within AppProvider');
  return ctx;
}
