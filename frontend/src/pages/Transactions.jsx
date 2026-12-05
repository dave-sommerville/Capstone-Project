import { useState } from "react";
import "./Finance.css";

const emptyForm = {
  description: "",
  amount: "",
  type: "Expense",
  category: "",
  date: "",
};

function Transactions() {
  const [transactions, setTransactions] = useState([]);
  const [form, setForm] = useState(emptyForm);
  const [editingId, setEditingId] = useState(null);

  function handleChange(e) {
    const { name, value } = e.target;

    setForm((previous) => ({
      ...previous,
      [name]: value,
      ...(name === "type" ? { category: "" } : {}),
    }));
  }

  function handleSubmit(e) {
    e.preventDefault();

    const amount = Number(form.amount);

    if (!Number.isFinite(amount) || amount <= 0) {
      return;
    }

    const transaction = {
      ...form,
      amount: amount,
      category: form.type === "Transfer"
        ? null
        : form.category,
    };

    if (editingId !== null) {
      setTransactions(
        transactions.map((item) =>
          item.id === editingId
            ? { ...transaction, id: editingId }
            : item
        )
      );
    } else {
      setTransactions([
        ...transactions,
        {
          ...transaction,
          id: crypto.randomUUID(),
        },
      ]);
    }

    setForm(emptyForm);
    setEditingId(null);
  }

  function handleEdit(transaction) {
    setForm({
      description: transaction.description,
      amount: transaction.amount,
      type: transaction.type,
      category: transaction.category || "",
      date: transaction.date,
    });

    setEditingId(transaction.id);
  }

  function handleDelete(id) {
    setTransactions(
      transactions.filter((item) => item.id !== id)
    );

    if (editingId === id) {
      setForm(emptyForm);
      setEditingId(null);
    }
  }

  const totalIncome = transactions
    .filter((item) => item.type === "Income")
    .reduce((total, item) => total + item.amount, 0);

  const totalExpenses = transactions
    .filter((item) => item.type === "Expense")
    .reduce((total, item) => total + item.amount, 0);

  const categories =
    form.type === "Income"
      ? ["Salary", "Freelance", "Other"]
      : ["Rent", "Food", "Transport", "Shopping", "Other"];

  return (
    <div className="finance-page">
      <h1>Transactions</h1>
      <p>Manage your income, expenses and transfers.</p>

      <p className="demo-notice">
        Local demonstration only — API integration pending.
      </p>

      <div className="finance-summary">
        <div className="finance-card">
          <h3>Total Income</h3>
          <h2 className="positive">
            ${totalIncome.toFixed(2)}
          </h2>
        </div>

        <div className="finance-card">
          <h3>Total Expenses</h3>
          <h2 className="negative">
            ${totalExpenses.toFixed(2)}
          </h2>
        </div>

        <div className="finance-card">
          <h3>Balance</h3>
          <h2>
            ${(totalIncome - totalExpenses).toFixed(2)}
          </h2>
        </div>
      </div>

      <div className="finance-card">
        <h2>
          {editingId !== null
            ? "Edit Transaction"
            : "Add Transaction"}
        </h2>

        <form
          className="finance-form"
          onSubmit={handleSubmit}
        >
          <label>Description</label>
          <input
            name="description"
            value={form.description}
            onChange={handleChange}
            required
          />

          <label>Amount</label>
          <input
            type="number"
            name="amount"
            min="0.01"
            step="0.01"
            value={form.amount}
            onChange={handleChange}
            required
          />

          <label>Transaction Type</label>
          <select
            name="type"
            value={form.type}
            onChange={handleChange}
          >
            <option>Income</option>
            <option>Expense</option>
            <option>Transfer</option>
          </select>

          {form.type !== "Transfer" && (
            <>
              <label>Category</label>
              <select
                name="category"
                value={form.category}
                onChange={handleChange}
                required
              >
                <option value="">Select Category</option>

                {categories.map((category) => (
                  <option key={category}>
                    {category}
                  </option>
                ))}
              </select>
            </>
          )}

          <label>Date</label>
          <input
            type="date"
            name="date"
            value={form.date}
            onChange={handleChange}
            required
          />

          <button type="submit">
            {editingId !== null
              ? "Update Transaction"
              : "Add Transaction"}
          </button>

          {editingId !== null && (
            <button
              type="button"
              onClick={() => {
                setEditingId(null);
                setForm(emptyForm);
              }}
            >
              Cancel
            </button>
          )}
        </form>
      </div>

      <div className="finance-card">
        <h2>Transaction History</h2>

        <div className="table-wrapper">
          <table className="finance-table">
            <thead>
              <tr>
                <th>Description</th>
                <th>Type</th>
                <th>Category</th>
                <th>Amount</th>
                <th>Date</th>
                <th>Actions</th>
              </tr>
            </thead>

            <tbody>
              {transactions.map((item) => (
                <tr key={item.id}>
                  <td>{item.description}</td>
                  <td>{item.type}</td>
                  <td>{item.category || "-"}</td>
                  <td>${item.amount.toFixed(2)}</td>
                  <td>{item.date}</td>

                  <td>
                    <button
                      className="edit-button"
                      onClick={() => handleEdit(item)}
                    >
                      Edit
                    </button>

                    <button
                      className="delete-button"
                      onClick={() => handleDelete(item.id)}
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {transactions.length === 0 && (
          <p>No transactions available.</p>
        )}
      </div>
    </div>
  );
}

export default Transactions;