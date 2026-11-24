
import Navbar from "./components/Navbar";
import Sidebar from "./components/Sidebar";
import Dashboard from "./pages/Dashboard";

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
