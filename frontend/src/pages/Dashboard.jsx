import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  BarElement,
  ArcElement,
  Title,
  Tooltip,
  Legend,
} from "chart.js";

import { Bar, Doughnut } from "react-chartjs-2";
import "./Dashboard.css";

ChartJS.register(
  CategoryScale,
  LinearScale,
  BarElement,
  ArcElement,
  Title,
  Tooltip,
  Legend
);

function Dashboard() {
  // Temporary demonstration data
  const totalIncome = 5000;
  const totalExpenses = 2000;
  const remainingBalance = totalIncome - totalExpenses;
  const walletBalance = 100000;

  function formatCurrency(amount) {
    return amount.toLocaleString("en-CA", {
      style: "currency",
      currency: "CAD",
    });
  }

  // Income and expense chart
  const financeData = {
    labels: ["Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
    datasets: [
      {
        label: "Income",
        data: [3000, 3500, 4000, 3800, 4500, totalIncome],
        backgroundColor: "#16a34a",
        borderRadius: 4,
      },
      {
        label: "Expenses",
        data: [1800, 2000, 2200, 1900, 2400, totalExpenses],
        backgroundColor: "#ef4444",
        borderRadius: 4,
      },
    ],
  };

  // Expense category chart
  const expenseData = {
    labels: ["Rent", "Food", "Transport", "Shopping", "Other"],
    datasets: [
      {
        data: [1000, 400, 300, 200, 100],
        backgroundColor: [
          "#2563eb",
          "#16a34a",
          "#f59e0b",
          "#8b5cf6",
          "#ef4444",
        ],
        borderWidth: 0,
      },
    ],
  };

  const chartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: "bottom",
      },
    },
  };

  return (
    <div className="dashboard">
      <h1>Financial Dashboard</h1>

      <p className="dashboard-description">
        Overview of your personal finances and virtual investments.
      </p>

      <p className="demo-notice">
        Demonstration data — API integration pending.
      </p>

      <div className="dashboard-cards">
        <div className="summary-card">
          <h3>Total Income</h3>
          <h2 className="income">
            {formatCurrency(totalIncome)}
          </h2>
        </div>

        <div className="summary-card">
          <h3>Total Expenses</h3>
          <h2 className="expense">
            {formatCurrency(totalExpenses)}
          </h2>
        </div>

        <div className="summary-card">
          <h3>Remaining Balance</h3>
          <h2 className="balance">
            {formatCurrency(remainingBalance)}
          </h2>
        </div>

        <div className="summary-card">
          <h3>Virtual Wallet</h3>
          <h2 className="wallet">
            {formatCurrency(walletBalance)}
          </h2>
        </div>
      </div>

      <div className="dashboard-charts">
        <div className="chart-card">
          <h2>Income vs Expenses</h2>

          <div className="chart-container">
            <Bar
              data={financeData}
              options={chartOptions}
            />
          </div>
        </div>

        <div className="chart-card">
          <h2>Expenses by Category</h2>

          <div className="chart-container">
            <Doughnut
              data={expenseData}
              options={chartOptions}
            />
          </div>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;