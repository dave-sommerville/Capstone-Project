import { useState } from "react";

import {
  assets,
  getWalletBalance,
  placeTrade,
  formatMoney,
} from "../services/marketDemo";

import "./Market.css";

function Market() {
  const [assetId, setAssetId] = useState("1");
  const [type, setType] = useState("Buy");
  const [quantity, setQuantity] = useState("");
  const [message, setMessage] = useState("");

  const [balance, setBalance] = useState(
    getWalletBalance()
  );

  const selectedAsset = assets.find(
    (asset) => asset.id === Number(assetId)
  );

  const estimatedTotal =
    selectedAsset.price * Number(quantity || 0);

  function handleTrade(e) {
    e.preventDefault();

    const result = placeTrade(assetId, type, quantity);

    setMessage(result);
    setBalance(getWalletBalance());

    if (result === "Trade completed successfully.") {
      setQuantity("");
    }
  }

  function selectTrade(id, tradeType) {
    setAssetId(String(id));
    setType(tradeType);
    setMessage("");
  }

  return (
    <div className="market-page">
      <h1>Fantasy Market</h1>
      <p>Buy and sell virtual investment assets.</p>

      <p className="market-notice">
        Demonstration prices and virtual trades only.
      </p>

      <div className="wallet-banner">
        <h3>Available Virtual Balance</h3>
        <h1>{formatMoney(balance)}</h1>
      </div>

      <div className="market-card">
        <h2>Available Assets</h2>

        <div className="market-table-wrapper">
          <table className="market-table">
            <thead>
              <tr>
                <th>Asset</th>
                <th>Symbol</th>
                <th>Type</th>
                <th>Price</th>
                <th>Actions</th>
              </tr>
            </thead>

            <tbody>
              {assets.map((asset) => (
                <tr key={asset.id}>
                  <td>{asset.name}</td>
                  <td>{asset.symbol}</td>
                  <td>{asset.type}</td>
                  <td>{formatMoney(asset.price)}</td>

                  <td>
                    <button
                      className="buy-button"
                      onClick={() =>
                        selectTrade(asset.id, "Buy")
                      }
                    >
                      Buy
                    </button>

                    <button
                      className="sell-button"
                      onClick={() =>
                        selectTrade(asset.id, "Sell")
                      }
                    >
                      Sell
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div className="market-card">
        <h2>Place a Trade</h2>

        <form
          className="market-form"
          onSubmit={handleTrade}
        >
          <label>Select Asset</label>

          <select
            value={assetId}
            onChange={(e) => setAssetId(e.target.value)}
          >
            {assets.map((asset) => (
              <option key={asset.id} value={asset.id}>
                {asset.name} ({asset.symbol})
              </option>
            ))}
          </select>

          <label>Trade Type</label>

          <select
            value={type}
            onChange={(e) => setType(e.target.value)}
          >
            <option>Buy</option>
            <option>Sell</option>
          </select>

          <label>Quantity</label>

          <input
            type="number"
            min="0.00000001"
            step="0.00000001"
            value={quantity}
            onChange={(e) => setQuantity(e.target.value)}
            required
          />

          <p>
            Price per unit: {formatMoney(selectedAsset.price)}
          </p>

          <h3>
            Estimated Total: {formatMoney(estimatedTotal)}
          </h3>

          <button type="submit">
            Confirm {type}
          </button>
        </form>

        {message && (
          <p className="market-message" role="status">
            {message}
          </p>
        )}
      </div>
    </div>
  );
}

export default Market;