import { createContext, useContext, useState } from "react";

interface User {
  userId: string;
  firstName: string;
  lastName: string;
  username: string;
  email: string;
   profileImageUrl?: string;
}

interface AuthContextType {
  token: string | null;
  user: User | null;
  login: (token: string, user: User) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({
  children,
}: {
  children: React.ReactNode;
}) {
  const [token, setToken] = useState(localStorage.getItem("token"));

  const [user, setUser] = useState<User | null>(
    JSON.parse(localStorage.getItem("user") || "null")
  );

  const login = (jwt: string, user: User) => {
    localStorage.setItem("token", jwt);
    localStorage.setItem("user", JSON.stringify(user));

    setToken(jwt);
    setUser(user);
  };

  const logout = () => {
    localStorage.clear();

    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext)!;
}