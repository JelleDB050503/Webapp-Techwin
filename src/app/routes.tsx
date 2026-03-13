import { createBrowserRouter } from 'react-router';
import { LoginScreen } from './components/screens/LoginScreen';
import { RoleSelection } from './components/screens/RoleSelection';
import { Dashboard } from './components/screens/Dashboard';
import { WorksiteDetail } from './components/screens/WorksiteDetail';
import { ItemRegistration } from './components/screens/ItemRegistration';
import { SignatureScreen } from './components/screens/SignatureScreen';
import { ReportScreen } from './components/screens/ReportScreen';

export const router = createBrowserRouter([
  {
    path: '/',
    Component: LoginScreen,
  },
  {
    path: '/role',
    Component: RoleSelection,
  },
  {
    path: '/dashboard',
    Component: Dashboard,
  },
  {
    path: '/worksite/:id',
    Component: WorksiteDetail,
  },
  {
    path: '/worksite/:id/items/:itemId',
    Component: ItemRegistration,
  },
  {
    path: '/worksite/:id/signature',
    Component: SignatureScreen,
  },
  {
    path: '/worksite/:id/report',
    Component: ReportScreen,
  },
]);
