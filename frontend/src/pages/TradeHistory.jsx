import { useState } from "react";

import {
  getTrades,
  formatMoney,
} from "../services/marketDemo";

import "./Market.css";

function TradeHistory() {
  const [filter, setFilter] = useState("All");

  const trades = getTrades();

  const filteredTrades =
    filter === "All"
      ? trades
      : trades.filter((trade) => trade.type === filter);

  return (
    <div className="market-page">
      <h1>Trade History</h1>
      <p>Review your previous buying and selling activity.</p>

      <p className="market-notice">
        Demonstration trades — API integration pending.
      </p>

      <div className="market-card">
        <label>Filter Trades: </label>

        <select
          className="market-select"
          value={filter}
          onChange={(e) => setFilter(e.target.value)}
        >
          <option>All</option>
          <option>Buy</option>
          <option>Sell</option>
        </select>
      </div>

      <div className="market-card">
        <h2>Previous Trades</h2>

        <div className="market-table-wrapper">
          <table className="market-table">
            <thead>
              <tr>
                <th>Asset</th>
                <th>Type</th>
                <th>Quantity</th>
                <th>Price</th>
                <th>Total</th>
                <th>Date</th>
              </tr>
            </thead>

            <tbody>
              {filteredTrades.map((trade) => (
                <tr key={trade.id}>
                  <td>{trade.symbol}</td>

                  <td
                    className={
                      trade.type === "Buy"
                        ? "market-positive"
                        : "market-negative"
                    }
                  >
                    {trade.type}
                  </td>

                  <td>{trade.quantity}</td>
                  <td>{formatMoney(trade.price)}</td>
                  <td>{formatMoney(trade.total)}</td>
                  <td>{trade.date}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {filteredTrades.length === 0 && (
          <p>No trades available.</p>
        )}
      </div>
    </div>
  );
}

export default TradeHistory;