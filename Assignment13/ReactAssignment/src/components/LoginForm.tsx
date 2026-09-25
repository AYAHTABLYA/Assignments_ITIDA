import React, { useState } from "react";
import type { User } from "../types/user";
import { useUser } from ".././context/UserContext";

interface LoginFormProps {
  onSuccess: () => void;
  onGoToRegister: () => void;
}

const LoginForm: React.FC<LoginFormProps> = ({ onSuccess, onGoToRegister }) => {
  const { setUser } = useUser();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError("");

    const raw = localStorage.getItem("user-profile-manager:user");
    if (!raw) {
      setError("No registered user found. Please register first.");
      return;
    }

    const storedUser: User = JSON.parse(raw);

    if (storedUser.email !== email.trim() || storedUser.password !== password) {
      setError("Invalid email or password.");
      return;
    }

    setUser(storedUser);
    onSuccess();
  };

  return (
    <div className="container">
      <h2>Login</h2>
      <form onSubmit={handleSubmit} noValidate>
        <div className="field">
          <label htmlFor="loginEmail">Email</label>
          <input
            id="loginEmail"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </div>
        <div className="field">
          <label htmlFor="loginPassword">Password</label>
          <input
            id="loginPassword"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>
        {error && <div className="error">{error}</div>}
        <div className="actions">
          <button type="submit" className="primary">
            Login
          </button>
        </div>
      </form>
      <div className="switch-link">
        Don&apos;t have a profile yet? <a onClick={onGoToRegister}>Register</a>
      </div>
    </div>
  );
};

export default LoginForm;
