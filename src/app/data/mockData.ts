export interface User {
  id: string;
  name: string;
  initials: string;
  pin: string;
}

export type ProjectType = 'New Build' | 'Renovation' | 'Inspection';
export type WorksiteStatus = 'Scheduled' | 'In Progress' | 'Completed';
export type ItemStatus = 'Pending' | 'Installed' | 'Issue';
export type ItemType = 'Window' | 'Door' | 'Sliding Door' | 'Bay Window';

export interface InstallationItem {
  id: string;
  type: ItemType;
  description: string;
  floor: string;
  location: string;
  quantity: number;
  status: ItemStatus;
  remark?: string;
  photos: string[];
}

export interface Note {
  id: string;
  text: string;
  author: string;
  isFollowUp: boolean;
  createdAt: string;
  assignedTo?: string;
}

export interface Material {
  id: string;
  articleCode: string;
  name: string;
  quantity: number;
  unit: string;
  pricePerUnit: number;
}

export interface Worksite {
  id: string;
  address: string;
  city: string;
  postalCode: string;
  contactPerson: string;
  contactPhone: string;
  projectType: ProjectType;
  status: WorksiteStatus;
  date: string;
  crew: string[];
  items: InstallationItem[];
  notes: Note[];
  materials: Material[];
  customerName?: string;
  signatureData?: string;
}

export interface Article {
  code: string;
  name: string;
  unit: string;
  price: number;
}

export const USERS: User[] = [
  { id: '1', name: 'Jan Pieters', initials: 'JP', pin: '1234' },
  { id: '2', name: 'Marc Dubois', initials: 'MD', pin: '1234' },
  { id: '3', name: 'Lisa Claeys', initials: 'LC', pin: '1234' },
  { id: '4', name: 'Tom Vandenberghe', initials: 'TV', pin: '1234' },
];

export const WORKSITES: Worksite[] = [
  {
    id: 'ws1',
    address: 'Nieuwstraat 45',
    city: 'Gent',
    postalCode: '9000',
    contactPerson: 'Peter Janssen',
    contactPhone: '+32 9 123 45 67',
    projectType: 'New Build',
    status: 'In Progress',
    date: '2026-03-13',
    crew: ['Jan Pieters', 'Tom Vandenberghe'],
    items: [
      { id: 'i1', type: 'Window', description: 'PVC raam 120×140cm', floor: 'Ground floor', location: 'Living room', quantity: 2, status: 'Installed', remark: 'Installed without issues', photos: ['photo1'] },
      { id: 'i2', type: 'Window', description: 'PVC raam 80×120cm', floor: 'Ground floor', location: 'Kitchen', quantity: 1, status: 'Pending', photos: [] },
      { id: 'i3', type: 'Door', description: 'Entrance door 100×220cm', floor: 'Ground floor', location: 'Entrance', quantity: 1, status: 'Issue', remark: 'Frame not level — needs adjustment', photos: ['photo2'] },
      { id: 'i4', type: 'Window', description: 'PVC raam 60×90cm', floor: '1st floor', location: 'Bedroom 1', quantity: 2, status: 'Pending', photos: [] },
      { id: 'i5', type: 'Window', description: 'PVC raam 60×90cm', floor: '1st floor', location: 'Bedroom 2', quantity: 1, status: 'Installed', photos: [] },
      { id: 'i6', type: 'Sliding Door', description: 'Garden sliding door 200×220cm', floor: 'Ground floor', location: 'Garden', quantity: 1, status: 'Pending', photos: [] },
    ],
    notes: [
      { id: 'n1', text: 'Customer requests extra sealing around kitchen window', author: 'Jan Pieters', isFollowUp: false, createdAt: '09:30' },
      { id: 'n2', text: 'Front door frame needs replacement — order from supplier', author: 'Jan Pieters', isFollowUp: true, createdAt: '10:15', assignedTo: 'Backoffice' },
    ],
    materials: [
      { id: 'm1', articleCode: 'SIL-001', name: 'Silicone kit white', quantity: 3, unit: 'pcs', pricePerUnit: 4.95 },
      { id: 'm2', articleCode: 'SCR-M6', name: 'Mounting screws M6 (box)', quantity: 1, unit: 'box', pricePerUnit: 8.50 },
      { id: 'm3', articleCode: 'FOAM-001', name: 'Expanding foam', quantity: 2, unit: 'pcs', pricePerUnit: 7.20 },
    ],
  },
  {
    id: 'ws2',
    address: 'Brugsesteenweg 112',
    city: 'Kortrijk',
    postalCode: '8500',
    contactPerson: 'Marie Declercq',
    contactPhone: '+32 56 789 01 23',
    projectType: 'Renovation',
    status: 'Scheduled',
    date: '2026-03-13',
    crew: ['Marc Dubois', 'Lisa Claeys'],
    items: [
      { id: 'i7', type: 'Window', description: 'Wooden frame 90×130cm', floor: 'Ground floor', location: 'Living room', quantity: 3, status: 'Pending', photos: [] },
      { id: 'i8', type: 'Door', description: 'Rear door 90×210cm', floor: 'Ground floor', location: 'Back yard', quantity: 1, status: 'Pending', photos: [] },
      { id: 'i9', type: 'Bay Window', description: 'Bay window 180×160cm', floor: 'Ground floor', location: 'Dining room', quantity: 1, status: 'Pending', photos: [] },
    ],
    notes: [],
    materials: [],
  },
  {
    id: 'ws3',
    address: 'Antwerpsestraat 8',
    city: 'Mechelen',
    postalCode: '2800',
    contactPerson: 'Frank Wouters',
    contactPhone: '+32 15 456 78 90',
    projectType: 'Inspection',
    status: 'Scheduled',
    date: '2026-03-14',
    crew: ['Jan Pieters'],
    items: [
      { id: 'i10', type: 'Window', description: 'PVC raam 120×140cm', floor: 'Various floors', location: 'Various', quantity: 8, status: 'Pending', photos: [] },
    ],
    notes: [
      { id: 'n3', text: 'Follow-up inspection after renovation last month', author: 'Backoffice', isFollowUp: false, createdAt: '08:00' },
    ],
    materials: [],
  },
  {
    id: 'ws4',
    address: 'Leopoldplein 22',
    city: 'Hasselt',
    postalCode: '3500',
    contactPerson: 'Nathalie Lemmens',
    contactPhone: '+32 11 234 56 78',
    projectType: 'New Build',
    status: 'Scheduled',
    date: '2026-03-16',
    crew: ['Tom Vandenberghe', 'Marc Dubois'],
    items: [
      { id: 'i11', type: 'Window', description: 'Aluminium frame 100×120cm', floor: 'Ground floor', location: 'Office space', quantity: 4, status: 'Pending', photos: [] },
      { id: 'i12', type: 'Door', description: 'Glass door 100×220cm', floor: 'Ground floor', location: 'Entrance hall', quantity: 2, status: 'Pending', photos: [] },
      { id: 'i13', type: 'Sliding Door', description: 'Terrace sliding door 300×230cm', floor: 'Ground floor', location: 'Terrace', quantity: 2, status: 'Pending', photos: [] },
    ],
    notes: [],
    materials: [],
  },
];

export const ARTICLES: Article[] = [
  { code: 'SIL-001', name: 'Silicone kit white', unit: 'pcs', price: 4.95 },
  { code: 'SIL-002', name: 'Silicone kit gray', unit: 'pcs', price: 4.95 },
  { code: 'SIL-003', name: 'Silicone kit black', unit: 'pcs', price: 5.25 },
  { code: 'SCR-M6', name: 'Mounting screws M6 (box)', unit: 'box', price: 8.50 },
  { code: 'SCR-M8', name: 'Mounting screws M8 (box)', unit: 'box', price: 9.75 },
  { code: 'FOAM-001', name: 'Expanding foam', unit: 'pcs', price: 7.20 },
  { code: 'STRIP-001', name: 'Weather sealing strip 5m', unit: 'roll', price: 12.50 },
  { code: 'ANCH-001', name: 'Frame anchor 10 pcs', unit: 'pack', price: 6.80 },
  { code: 'SHIM-001', name: 'Leveling shims pack', unit: 'pack', price: 3.50 },
  { code: 'TAPE-001', name: 'Compri-band 15/4-9', unit: 'roll', price: 22.00 },
];
