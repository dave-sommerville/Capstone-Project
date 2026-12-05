import { useState } from "react";

import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  BarElement,
  ArcElement,
  Tooltip,
  Legend,
} from "chart.js";

import { Bar, Doughnut } from "react-chartjs-2";
import "./Finance.css";

ChartJS.register(
  CategoryScale,
  LinearScale,
  BarElement,
  ArcElement,
  Tooltip,
  Legend
);

function Reports() {
  const [month, setMonth] = useState("2026-12");

  const sampleReports = {
    "2026-11": {
      income: 4500,
      expenses: 2400,
      categories: [1200, 500, 300, 250, 150],
    },
    "2026-12": {
      income: 5000,
      expenses: 2000,
      categories: [1000, 400, 300, 200, 100],
    },
  };

  const report = sampleReports[month] || {
    income: 0,
    expenses: 0,
    categories: [0, 0, 0, 0, 0],
  };

  const financeData = {
    labels: ["Income", "Expenses"],
    datasets: [
      {
        label: "Amount",
        data: [report.income, report.expenses],
        backgroundColor: ["#16a34a", "#ef4444"],
      },
    ],
  };

  const categoryData = {
    labels: ["Rent", "Food", "Transport", "Shopping", "Other"],
    datasets: [
      {
        data: report.categories,
        backgroundColor: [
          "#2563eb",
          "#16a34a",
          "#f59e0b",
          "#8b5cf6",
          "#ef4444",
        ],
      },
    ],
  };

  const options = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: "bottom",
      },
    },
  };

  return (
    <div className="finance-page">
      <h1>Financial Reports</h1>
      <p>Review your income and spending activity.</p>

      <p className="demo-notice">
        Demonstration reports — API integration pending.
      </p>

      <div className="finance-card">
        <label>Select Month</label>

        <select
          className="report-select"
          value={month}
          onChange={(e) => setMonth(e.target.value)}
        >
          <option value="2026-11">November 2026</option>
          <option value="2026-12">December 2026</option>
        </select>
      </div>

      <div className="finance-summary">
        <div className="finance-card">
          <h3>Total Income</h3>
          <h2 className="positive">
            ${report.income.toFixed(2)}
          </h2>
        </div>

        <div className="finance-card">
          <h3>Total Expenses</h3>
          <h2 className="negative">
            ${report.expenses.toFixed(2)}
          </h2>
        </div>

        <div className="finance-card">
          <h3>Remaining Balance</h3>
          <h2>
            ${(report.income - report.expenses).toFixed(2)}
          </h2>
        </div>
      </div>

      <div className="finance-charts">
        <div className="finance-card">
          <h2>Income vs Expenses</h2>

          <div className="finance-chart">
            <Bar data={financeData} options={options} />
          </div>
        </div>

        <div className="finance-card">
          <h2>Spending by Category</h2>

          <div className="finance-chart">
            <Doughnut
              data={categoryData}
              options={options}
            />
          </div>
        </div>
      </div>
    </div>
  );
}

export default Reports;