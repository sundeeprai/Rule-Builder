import { Outlet } from '@tanstack/react-router';
import './App.css';
import Sidebar from './Components/Sidebar';

function App() {
  return (
    <div className="app">
      <Sidebar />
      <main className="main-content">
        <Outlet />
      </main>
    </div>
  );
}

export default App