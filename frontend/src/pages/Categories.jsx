import { useState } from "react";
import "./Finance.css";

function Categories() {
  const [categories, setCategories] = useState([]);
  const [name, setName] = useState("");
  const [type, setType] = useState("Expense");
  const [editingId, setEditingId] = useState(null);

  function handleSubmit(e) {
    e.preventDefault();

    if (!name.trim()) {
      return;
    }

    if (editingId !== null) {
      setCategories(
        categories.map((category) =>
          category.id === editingId
            ? { ...category, name: name.trim(), type }
            : category
        )
      );
    } else {
      setCategories([
        ...categories,
        {
          id: crypto.randomUUID(),
          name: name.trim(),
          type,
        },
      ]);
    }

    setName("");
    setType("Expense");
    setEditingId(null);
  }

  function handleEdit(category) {
    setName(category.name);
    setType(category.type);
    setEditingId(category.id);
  }

  function handleDelete(id) {
    setCategories(
      categories.filter((category) => category.id !== id)
    );

    if (editingId === id) {
      setEditingId(null);
      setName("");
      setType("Expense");
    }
  }

  return (
    <div className="finance-page">
      <h1>Categories</h1>
      <p>Manage your income and expense categories.</p>

      <p className="demo-notice">
        Local demonstration only — API integration pending.
      </p>

      <div className="finance-card">
        <h2>
          {editingId !== null
            ? "Edit Category"
            : "Add Category"}
        </h2>

        <form
          className="finance-form"
          onSubmit={handleSubmit}
        >
          <label>Category Name</label>

          <input
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="Enter category name"
            required
          />

          <label>Category Type</label>

          <select
            value={type}
            onChange={(e) => setType(e.target.value)}
          >
            <option>Income</option>
            <option>Expense</option>
          </select>

          <button type="submit">
            {editingId !== null
              ? "Update Category"
              : "Add Category"}
          </button>
        </form>
      </div>

      <div className="finance-card">
        <h2>My Categories</h2>

        <table className="finance-table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Type</th>
              <th>Actions</th>
            </tr>
          </thead>

          <tbody>
            {categories.map((category) => (
              <tr key={category.id}>
                <td>{category.name}</td>
                <td>{category.type}</td>
                <td>
                  <button
                    className="edit-button"
                    onClick={() => handleEdit(category)}
                  >
                    Edit
                  </button>

                  <button
                    className="delete-button"
                    onClick={() => handleDelete(category.id)}
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        {categories.length === 0 && (
          <p>No categories available.</p>
        )}
      </div>
    </div>
  );
}

export default Categories;