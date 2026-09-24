import { Link } from "react-router-dom";
import "./style.css";

function Navbar() {
  return (
    <header className="navbar">
      <Link to="/" className="navbar_brand">
        Movie Explorer
      </Link>
    </header>
  );
}

export default Navbar;
