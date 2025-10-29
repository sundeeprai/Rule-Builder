import React from 'react';
import { Link } from '@tanstack/react-router';

const Sidebar: React.FC = () => {
  return (
    <div className="sidebar">
      <div className="sidebar-header">
        <h2>Rule Builder</h2>
      </div>
      <nav className="sidebar-nav">
        <ul>
          <li>
            <Link to="/rules" className="nav-link" activeProps={{ className: 'active' }}>
              Rules
            </Link>
          </li>
          <li>
            <Link to="/transactions" className="nav-link" activeProps={{ className: 'active' }}>
              Transactions
            </Link>
          </li>
          <li>
            <Link to="/transaction-lines" className="nav-link" activeProps={{ className: 'active' }}>
              Transaction Lines
            </Link>
          </li>
        </ul>
      </nav>
    </div>
  );
};

export default Sidebar;