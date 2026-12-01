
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
        <li>Market</li>
        <li>Virtual Wallet</li>
        <li>Portfolio</li>
        <li>Trade History</li>
        <li>Leaderboard</li>
      </ul>
    </aside>
  );
}

export default Sidebar;
