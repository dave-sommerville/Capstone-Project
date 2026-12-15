import {
  assets,
  getHoldings,
  formatMoney,
} from "../services/marketDemo";

import "./Market.css";

function Portfolio() {
  const holdings = getHoldings();

  const portfolio = holdings.map((holding) => {
    const asset = assets.find(
      (item) => item.id === holding.assetId
    );

    const currentPrice = asset.price;

    const investedAmount =
      holding.averagePrice * holding.quantity;

    const currentValue =
      currentPrice * holding.quantity;

    const profitLoss = currentValue - investedAmount;

    return {
      ...holding,
      currentPrice,
      investedAmount,
      currentValue,
      profitLoss,
    };
  });

  const totalInvested = portfolio.reduce(
    (total, item) => total + item.investedAmount,
    0
  );

  const totalValue = portfolio.reduce(
    (total, item) => total + item.currentValue,
    0
  );

  const totalProfitLoss = totalValue - totalInvested;

  return (
    <div className="market-page">
      <h1>Portfolio</h1>
      <p>Track your virtual investments and holdings.</p>

      <p className="market-notice">
        Demonstration portfolio — API integration pending.
      </p>

      <div className="market-summary">
        <div className="market-card">
          <h3>Total Invested in Current Holdings</h3>
          <h2>{formatMoney(totalInvested)}</h2>
        </div>

        <div className="market-card">
          <h3>Portfolio Value</h3>
          <h2>{formatMoney(totalValue)}</h2>
        </div>

        <div className="market-card">
          <h3>Unrealized Profit / Loss</h3>

          <h2
            className={
              totalProfitLoss >= 0
                ? "market-positive"
                : "market-negative"
            }
          >
            {formatMoney(totalProfitLoss)}
          </h2>
        </div>
      </div>

      <div className="market-card">
        <h2>My Holdings</h2>

        <div className="market-table-wrapper">
          <table className="market-table">
            <thead>
              <tr>
                <th>Asset</th>
                <th>Quantity</th>
                <th>Average Price</th>
                <th>Current Price</th>
                <th>Current Value</th>
                <th>Profit / Loss</th>
              </tr>
            </thead>

            <tbody>
              {portfolio.map((item) => (
                <tr key={item.assetId}>
                  <td>{item.symbol}</td>
                  <td>{item.quantity}</td>

                  <td>
                    {formatMoney(item.averagePrice)}
                  </td>

                  <td>
                    {formatMoney(item.currentPrice)}
                  </td>

                  <td>
                    {formatMoney(item.currentValue)}
                  </td>

                  <td
                    className={
                      item.profitLoss >= 0
                        ? "market-positive"
                        : "market-negative"
                    }
                  >
                    {formatMoney(item.profitLoss)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {portfolio.length === 0 && (
          <p>No holdings available. Buy assets to get started.</p>
        )}
      </div>
    </div>
  );
}

export default Portfolio;