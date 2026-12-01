
import { Link } from "react-router-dom";

function Sidebar() {
  return (
    <aside className="sidebar">
      <h3>Overview</h3>
      <ul>
        <li><Link to="/">Dashboard</Link></li>
      </ul>

      <h3>Personal Finance</h3>
      <ul>
        <li><Link to="/accounts">Accounts</Link></li>
        <li><Link to="/transactions">Transactions</Link></li>
        <li><Link to="/categories">Categories</Link></li>
        <li><Link to="/budgets">Budgets</Link></li>
        <li><Link to="/reports">Reports</Link></li>
      </ul>

      <h3>Fantasy Market</h3>
      <ul>
        <li><Link to="/market">Market</Link></li>
        <li><Link to="/wallet">Virtual Wallet</Link></li>
        <li><Link to="/portfolio">Portfolio</Link></li>
        <li><Link to="/trades">Trade History</Link></li>
        <li><Link to="/leaderboard">Leaderboard</Link></li>
      </ul>
    </aside>
  );
}

export default Sidebar;
