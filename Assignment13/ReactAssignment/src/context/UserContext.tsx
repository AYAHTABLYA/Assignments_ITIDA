import React, { createContext, useContext, useState, useCallback } from "react";
import type { User } from "../types";

interface UserContextType {
  user: User | null;
  setUser: (user: User) => void;
  updateUser: (user: User) => void;
  logout: () => void;
}

const UserContext = createContext<UserContextType | undefined>(undefined);

// 2. Provider component: holds the actual state and exposes actions
export const UserProvider: React.FC<{ children: React.ReactNode }> = ({
  children,
}) => {
  const [user, setUserState] = useState<User | null>(null);

  const setUser = useCallback((newUser: User) => {
    setUserState(newUser);
  }, []);

  const updateUser = useCallback((updated: User) => {
    setUserState(updated);
  }, []);

  const logout = useCallback(() => {
    setUserState(null);
  }, []);

  return (
    <UserContext.Provider value={{ user, setUser, updateUser, logout }}>
      {children}
    </UserContext.Provider>
  );
};

export function useUser(): UserContextType {
  const ctx = useContext(UserContext);
  if (!ctx) {
    throw new Error("useUser must be used within a UserProvider");
  }
  return ctx;
}
