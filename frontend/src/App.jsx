
import Navbar from "./components/Navbar";
import Sidebar from "./components/Sidebar";
import Dashboard from "./pages/Dashboard";
import "./App.css";

function App() {
  return (
    <>
      <Navbar />

      <div className="app-layout">
        <Sidebar />
        <Dashboard />
      </div>
    </>
  );
}

export default App;
