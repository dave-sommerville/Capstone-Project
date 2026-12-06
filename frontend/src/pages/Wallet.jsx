import {
  assets,
  getWalletBalance,
  getHoldings,
  formatMoney,
} from "../services/marketDemo";

import "./Market.css";

function Wallet() {
  const balance = getWalletBalance();
  const holdings = getHoldings();

  const investmentValue = holdings.reduce(
    (total, holding) => {
      const asset = assets.find(
        (item) => item.id === holding.assetId
      );

      return total + holding.quantity * asset.price;
    },
    0
  );

  const totalValue = balance + investmentValue;

  return (
    <div className="market-page">
      <h1>Virtual Wallet</h1>
      <p>Manage your virtual investment balance.</p>

      <p className="market-notice">
        Simulation only — API integration pending.
      </p>

      <div className="wallet-banner">
        <h3>Available Balance</h3>
        <h1>{formatMoney(balance)}</h1>
        <p>Virtual money only</p>
      </div>

      <div className="market-summary">
        <div className="market-card">
          <h3>Starting Balance</h3>
          <h2>{formatMoney(100000)}</h2>
        </div>

        <div className="market-card">
          <h3>Investment Value</h3>
          <h2>{formatMoney(investmentValue)}</h2>
        </div>

        <div className="market-card">
          <h3>Total Account Value</h3>
          <h2>{formatMoney(totalValue)}</h2>
        </div>
      </div>

      <div className="market-card">
        <h2>About Your Wallet</h2>

        <p>
          Your virtual wallet starts with $100,000.
          You can use this balance to buy and sell
          assets in the Fantasy Market.
        </p>

        <p>No real money is involved.</p>
      </div>
    </div>
  );
}

export default Wallet;