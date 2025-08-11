import axios from 'axios';

const API_BASE = 'http://localhost:5063';

export const fetchCurrencies = (page = 1, count = 10) =>
  axios.get(`${API_BASE}/currencies`, { params: { page, count } });

// export const fetchCurrencyDetails = (id) =>
//   axios.get(`${API_BASE}/currencies/${id}`);

export const fetchCurrencyDetails = (id) =>
axios({
  method: 'get',
  url: `${API_BASE}/currencies/${id}`,
})
  .then(function (response) { return response.data });