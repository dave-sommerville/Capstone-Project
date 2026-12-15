import { BrowserRouter, Routes, Route } from "react-router-dom";

import Navbar from "./components/Navbar";
import Sidebar from "./components/Sidebar";

import Login from "./pages/Login";
import Register from "./pages/Register";
import Dashboard from "./pages/Dashboard";
import Transactions from "./pages/Transactions";
import Categories from "./pages/Categories";
import Budgets from "./pages/Budgets";
import Reports from "./pages/Reports";
import Market from "./pages/Market";
import Wallet from "./pages/Wallet";
import Portfolio from "./pages/Portfolio";
import TradeHistory from "./pages/TradeHistory";
import Leaderboard from "./pages/Leaderboard";

import "./App.css";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />

        <Route
          path="/*"
          element={
            <>
              <Navbar />

              <div className="app-layout">
                <Sidebar />

                <Routes>
                  <Route path="/" element={<Dashboard />} />
                  <Route path="/transactions" element={<Transactions />} />
                  <Route path="/categories" element={<Categories />} />
                  <Route path="/budgets" element={<Budgets />} />
                  <Route path="/reports" element={<Reports />} />
                  <Route path="/market" element={<Market />} />
                  <Route path="/wallet" element={<Wallet />} />
                  <Route path="/portfolio" element={<Portfolio />} />
                  <Route path="/trades" element={<TradeHistory />} />
                  <Route path="/leaderboard" element={<Leaderboard />} />
                </Routes>
              </div>
            </>
          }
        />
      </Routes>
    </BrowserRouter>
  );
}

export default App;