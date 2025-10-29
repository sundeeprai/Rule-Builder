import { createRootRoute, createRoute, createRouter } from '@tanstack/react-router';
import App from './App';
import RulesTable from './Components/Rules/RulesTable';
import TransactionsTable from './Components/Transactions/TransactionsTable';
import TransactionLinesTable from './Components/TransactionLines/TransactionLinesTable';

// Root route component
const RootComponent = () => <App />;

// Root route
export const rootRoute = createRootRoute({
  component: RootComponent,
});

// Index route (redirects to /rules)
const indexRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/',
  component: () => <RulesTable />,
});

// Rules route
const rulesRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/rules',
  component: () => <RulesTable />,
});

// Transactions route
const transactionsRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/transactions',
  component: () => <TransactionsTable />,
});

// Transaction Lines route
const transactionLinesRoute = createRoute({
  getParentRoute: () => rootRoute,
  path: '/transaction-lines',
  component: () => <TransactionLinesTable />,
});

// Route tree
const routeTree = rootRoute.addChildren([
  indexRoute,
  rulesRoute,
  transactionsRoute,
  transactionLinesRoute,
]);

// Create router instance
export const router = createRouter({ routeTree });

// Register router type for TypeScript
declare module '@tanstack/react-router' {
  interface Register {
    router: typeof router;
  }
}
