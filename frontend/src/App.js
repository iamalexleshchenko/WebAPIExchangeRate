import React from "react";
import { BrowserRouter as Router, Routes, Route, Link } from "react-router-dom";
import CurrencyList from './components/CurrencyList';
import CurrencyDetails from './components/CurrencyDetails';

function App() {
  return (
    <Router>
      <nav style={{ padding: "10px", borderBottom: "1px solid #ccc" }}>
        <Link to="/">Список валют</Link>
      </nav>
      <Routes>
        <Route path="/" element={<CurrencyList />} />
        <Route path="/currencies/:id" element={<CurrencyDetails />} />
      </Routes>
    </Router>
  );
}

export default App;
