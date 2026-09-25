import React from "react";
import { useUser } from "../context/UserContext";

const Navbar: React.FC = () => {
  const { user } = useUser();

  return (
    <nav className="navbar">
      <span className="brand">User Profile Manager</span>
      <span>{user ? `Hello, ${user.fullName}` : "Not logged in"}</span>
    </nav>
  );
};

export default Navbar;
