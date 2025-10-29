import React, { useEffect, useState } from "react";
import "./App.css";

function App() {
  const [quote, setQuote] = useState(null);
  const [backgroundUrl, setBackgroundUrl] = useState("");
  const [errorMessage, setErrorMessage] = useState(null);
  // Load initial quote + background
  useEffect(() => {
    fetch("https://localhost:7081/quote/random") // Adjust port if needed
      .then((res) => res.json())
      .then((data) => {
        setQuote(data.quote);
        setBackgroundUrl(data.backgroundUrl);
      })
      .catch((err) => console.error("Error fetching data:", err));
  }, []);

  const fetchNewQuote = () => {
    fetch("https://localhost:7081/quote/random")
      .then((res) => res.json())
      .then((data) => {
        if (data.error) {
          setErrorMessage(data.error); // trigger popup
        } else {
          setQuote(data.quote);
        }
      })
      .catch((err) => console.error("Error fetching new quote:", err));
  };

  return (
    <div
      className="app"
      style={{
        backgroundImage: `url(${backgroundUrl})`,
        backgroundSize: "cover",
        minHeight: "100vh",
        display: "flex",
        justifyContent: "center",
        alignItems: "center",
        flexDirection: "column",
        color: "white",
        textShadow: "2px 2px 4px black"
      }}
    >
      {quote && (
        <div className="quote-box">
          <h1>{quote.q}</h1>
          <p>- {quote.a}</p>
        </div>
      )}

      <button className="btn" onClick={fetchNewQuote}>
        New Quote
      </button>

      {/* ✅ Popup with animation */}
      {errorMessage && (
        <div className="popup-overlay">
          <div className="popup">
            <p>{errorMessage}</p>
            <button className="btn" onClick={() => setErrorMessage(null)}>
              Dismiss
            </button>
          </div>
        </div>
      )}
    </div>
  );
}
export default App;
