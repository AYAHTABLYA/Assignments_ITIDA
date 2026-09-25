import React, { useState } from "react";
import { UserProvider, useUser } from ".//context/UserContext";
import Navbar from "./components/Navbar";
import RegistrationForm from "./components/RegistrationForm";
import ProfileCard from "./components/ProfileCard";
import LoginForm from "./components/LoginForm";

type View = "register" | "login" | "dashboard";

const AppContent: React.FC = () => {
  const { user } = useUser();
  const [view, setView] = useState<View>("register");

  return (
    <>
      <Navbar />

      {view === "register" && (
        <>
          <RegistrationForm onSuccess={() => setView("dashboard")} />
          <div className="switch-link">
            Already have a profile?{" "}
            <a onClick={() => setView("login")}>Login</a>
          </div>
        </>
      )}

      {view === "login" && (
        <LoginForm
          onSuccess={() => setView("dashboard")}
          onGoToRegister={() => setView("register")}
        />
      )}

      {view === "dashboard" && user && (
        <ProfileCard
          onEdit={() => setView("register")}
          onLoggedOut={() => setView("login")}
        />
      )}
    </>
  );
};

const App: React.FC = () => (
  <UserProvider>
    <AppContent />
  </UserProvider>
);

export default App;
