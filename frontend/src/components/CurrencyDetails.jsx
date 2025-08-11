import React, { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { fetchCurrencyDetails } from "../api";

function CurrencyDetails() {
  const { id } = useParams();

  const [currency, setCurrency] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    async function fetchCurrency() {
      setLoading(true);
      setError(null);

      try {
        const data = await fetchCurrencyDetails(id);

        if (!data) {
          throw new Error("Валюта не найдена");
        }

        setCurrency(data);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    }

    fetchCurrency();
  }, [id]);

  if (loading) return <div>Загрузка...</div>;
  if (error) return <div style={{ color: "red" }}>{error}</div>;
  if (!currency) return <div>Валюта не найдена</div>;

  return (
    <div>
      <h2>{currency.Name} ({currency.CharCode})</h2>
      <p>Курс: {currency.Value} руб.</p>
      <p>Обратный курс: {currency.ReverseRate.toFixed(6)} {currency.CharCode} за рубль</p>
      <p>Номинал: {currency.Nominal}</p>
      <p>Предыдущий курс: {currency.Previous} руб.</p>
    </div>
  );
}

export default CurrencyDetails;