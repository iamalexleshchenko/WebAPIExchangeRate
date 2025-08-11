import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";

function CurrenciesList() {
  const [currencies, setCurrencies] = useState([]);
  const [count, setCount] = useState(0);
  const [numCode, setNumCode] = useState("");
  const [charCode, setCharCode] = useState("");
  const [page, setPage] = useState(1);
  const limit = 20;

  useEffect(() => {
    const fetchData = async () => {
      let url = `http://localhost:5063/currencies?page=${page}&count=${limit}`;
      if (numCode) url += `&numCode=${numCode}`;
      else if (charCode) url += `&charCode=${charCode}`;

      const res = await fetch(url);
      const data = await res.json();
      setCurrencies(data.items);
      setCount(data.count);
    };

    fetchData();
  }, [numCode, charCode, page]);

  const totalPages = Math.ceil(count / limit);

  return (
    <div style={{ padding: "20px" }}>
      <h1>Список валют</h1>
      <div style={{ marginBottom: "10px" }}>
        <input
          type="text"
          placeholder="NumCode"
          value={numCode}
          onChange={(e) => setNumCode(e.target.value)}
          style={{ marginRight: "10px" }}
        />
        <input
          type="text"
          placeholder="CharCode"
          value={charCode}
          onChange={(e) => setCharCode(e.target.value)}
          style={{ marginRight: "10px" }}
        />
        <button onClick={() => setPage(1)}>Поиск</button>
      </div>

      <table border="1" cellPadding="8" cellSpacing="0" style={{ width: "100%" }}>
        <thead>
          <tr>
            <th>ID</th>
            <th>NumCode</th>
            <th>CharCode</th>
            <th>Nominal</th>
            <th>Name</th>
            <th>Value</th>
            <th>Previous</th>
          </tr>
        </thead>
        <tbody>
          {currencies.map((cur) => (
            <tr key={cur.ID}>
              <td><Link to={`/currencies/${cur.ID}`}>{cur.ID}</Link></td>
              <td>{cur.NumCode}</td>
              <td>{cur.CharCode}</td>
              <td>{cur.Nominal}</td>
              <td>{cur.Name}</td>
              <td>{cur.Value}</td>
              <td>{cur.Previous}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <div style={{ marginTop: "10px" }}>
        <button onClick={() => setPage(p => Math.max(p - 1, 1))} disabled={page === 1}>Предыдущая</button>
        <span style={{ margin: "0 10px" }}>Страница {page} из {totalPages}</span>
        <button onClick={() => setPage(p => Math.min(p + 1, totalPages))} disabled={page === totalPages}>Следующая</button>
      </div>
    </div>
  );
}

export default CurrenciesList;