import { useState } from "react";
import "./Finance.css";

function Budgets() {
  const [budgets, setBudgets] = useState([]);
  const [category, setCategory] = useState("");
  const [amount, setAmount] = useState("");
  const [month, setMonth] = useState("");
  const [editingId, setEditingId] = useState(null);

  function handleSubmit(e) {
    e.preventDefault();

    const budgetAmount = Number(amount);

    if (!Number.isFinite(budgetAmount) || budgetAmount <= 0) {
      return;
    }

    const budget = {
      category,
      amount: budgetAmount,
      month,
    };

    if (editingId !== null) {
      setBudgets(
        budgets.map((item) =>
          item.id === editingId
            ? { ...budget, id: editingId }
            : item
        )
      );
    } else {
      setBudgets([
        ...budgets,
        {
          ...budget,
          id: crypto.randomUUID(),
        },
      ]);
    }

    setCategory("");
    setAmount("");
    setMonth("");
    setEditingId(null);
  }

  function handleEdit(budget) {
    setCategory(budget.category);
    setAmount(budget.amount);
    setMonth(budget.month);
    setEditingId(budget.id);
  }

  function handleDelete(id) {
    setBudgets(
      budgets.filter((budget) => budget.id !== id)
    );

    if (editingId === id) {
      setEditingId(null);
      setCategory("");
      setAmount("");
      setMonth("");
    }
  }

  return (
    <div className="finance-page">
      <h1>Budgets</h1>
      <p>Create and manage your monthly budgets.</p>

      <p className="demo-notice">
        Local demonstration only — API integration pending.
      </p>

      <div className="finance-card">
        <h2>
          {editingId !== null
            ? "Edit Budget"
            : "Create Budget"}
        </h2>

        <form
          className="finance-form"
          onSubmit={handleSubmit}
        >
          <label>Category</label>

          <select
            value={category}
            onChange={(e) => setCategory(e.target.value)}
            required
          >
            <option value="">Select Category</option>
            <option>Food</option>
            <option>Rent</option>
            <option>Transport</option>
            <option>Shopping</option>
            <option>Other</option>
          </select>

          <label>Budget Amount</label>

          <input
            type="number"
            min="0.01"
            step="0.01"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
            required
          />

          <label>Month</label>

          <input
            type="month"
            value={month}
            onChange={(e) => setMonth(e.target.value)}
            required
          />

          <button type="submit">
            {editingId !== null
              ? "Update Budget"
              : "Create Budget"}
          </button>
        </form>
      </div>

      <div className="finance-card">
        <h2>My Budgets</h2>

        <table className="finance-table">
          <thead>
            <tr>
              <th>Category</th>
              <th>Budget Amount</th>
              <th>Month</th>
              <th>Actions</th>
            </tr>
          </thead>

          <tbody>
            {budgets.map((budget) => (
              <tr key={budget.id}>
                <td>{budget.category}</td>
                <td>${budget.amount.toFixed(2)}</td>
                <td>{budget.month}</td>
                <td>
                  <button
                    className="edit-button"
                    onClick={() => handleEdit(budget)}
                  >
                    Edit
                  </button>

                  <button
                    className="delete-button"
                    onClick={() => handleDelete(budget.id)}
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        {budgets.length === 0 && (
          <p>No budgets available.</p>
        )}
      </div>
    </div>
  );
}

export default Budgets;