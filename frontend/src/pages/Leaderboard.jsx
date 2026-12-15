import {
  assets,
  getWalletBalance,
  getHoldings,
  formatMoney,
} from "../services/marketDemo";

import "./Market.css";

function Leaderboard() {
  const holdingsValue = getHoldings().reduce(
    (total, holding) => {
      const asset = assets.find(
        (item) => item.id === holding.assetId
      );

      return total + holding.quantity * asset.price;
    },
    0
  );

  const myValue = getWalletBalance() + holdingsValue;

  const users = [
    { name: "Demo Trader 1", value: 125000 },
    { name: "Demo Trader 2", value: 118500 },
    { name: "Demo Trader 3", value: 110000 },
    { name: "Demo Trader 4", value: 95000 },
    { name: "You", value: myValue },
  ];

  const rankings = [...users].sort(
    (a, b) => b.value - a.value
  );

  return (
    <div className="market-page">
      <h1>Leaderboard</h1>
      <p>Compare virtual investment performance.</p>

      <p className="market-notice">
        Fictional rankings — API integration pending.
      </p>

      <div className="market-card">
        <h2>Top Investors</h2>

        <div className="market-table-wrapper">
          <table className="market-table">
            <thead>
              <tr>
                <th>Rank</th>
                <th>Investor</th>
                <th>Total Value</th>
                <th>Return</th>
              </tr>
            </thead>

            <tbody>
              {rankings.map((user, index) => {
                const returnPercentage =
                  ((user.value - 100000) / 100000) * 100;

                return (
                  <tr
                    key={user.name}
                    className={
                      user.name === "You"
                        ? "current-user"
                        : ""
                    }
                  >
                    <td>#{index + 1}</td>
                    <td>{user.name}</td>
                    <td>{formatMoney(user.value)}</td>

                    <td
                      className={
                        returnPercentage >= 0
                          ? "market-positive"
                          : "market-negative"
                      }
                    >
                      {returnPercentage.toFixed(2)}%
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}

export default Leaderboard;