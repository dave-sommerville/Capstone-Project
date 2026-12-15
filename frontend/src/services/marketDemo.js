export const assets = [
  {
    id: 1,
    name: "Apple",
    symbol: "AAPL",
    type: "Stock",
    price: 230,
  },
  {
    id: 2,
    name: "Microsoft",
    symbol: "MSFT",
    type: "Stock",
    price: 420,
  },
  {
    id: 3,
    name: "Bitcoin",
    symbol: "BTC",
    type: "Crypto",
    price: 95000,
  },
  {
    id: 4,
    name: "Ethereum",
    symbol: "ETH",
    type: "Crypto",
    price: 3500,
  },
];

let walletBalance = 100000;
let holdings = [];
let trades = [];

export function getWalletBalance() {
  return walletBalance;
}

export function getHoldings() {
  return [...holdings];
}

export function getTrades() {
  return [...trades];
}

export function formatMoney(amount) {
  return amount.toLocaleString("en-CA", {
    style: "currency",
    currency: "CAD",
  });
}

export function placeTrade(assetId, type, quantity) {
  const asset = assets.find(
    (item) => item.id === Number(assetId)
  );

  quantity = Number(quantity);

  if (!asset || !Number.isFinite(quantity) || quantity <= 0) {
    return "Please enter a valid asset and quantity.";
  }

  if (Number(quantity.toFixed(8)) !== quantity) {
    return "Quantity can have up to 8 decimal places.";
  }

  if (type !== "Buy" && type !== "Sell") {
    return "Invalid trade type.";
  }

  const total = Number(
    (asset.price * quantity).toFixed(8)
  );

  if (!Number.isFinite(total) || total <= 0) {
    return "Invalid trade amount.";
  }

  const holding = holdings.find(
    (item) => item.assetId === asset.id
  );

  if (type === "Buy") {
    if (walletBalance < total) {
      return "Insufficient wallet balance.";
    }

    if (holding) {
      const newQuantity = holding.quantity + quantity;

      holding.averagePrice =
        (holding.averagePrice * holding.quantity + total)
        / newQuantity;

      holding.quantity = Number(newQuantity.toFixed(8));
    } else {
      holdings.push({
        assetId: asset.id,
        name: asset.name,
        symbol: asset.symbol,
        quantity,
        averagePrice: asset.price,
      });
    }

    walletBalance -= total;
  }

  if (type === "Sell") {
    if (!holding || holding.quantity < quantity) {
      return "Insufficient asset quantity.";
    }

    holding.quantity = Number(
      (holding.quantity - quantity).toFixed(8)
    );

    walletBalance += total;

    holdings = holdings.filter(
      (item) => item.quantity > 0
    );
  }

  walletBalance = Number(walletBalance.toFixed(8));

  trades.unshift({
    id: crypto.randomUUID(),
    name: asset.name,
    symbol: asset.symbol,
    type,
    quantity,
    price: asset.price,
    total,
    date: new Date().toLocaleString(),
  });

  return "Trade completed successfully.";
}