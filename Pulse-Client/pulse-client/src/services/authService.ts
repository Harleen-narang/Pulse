import api from "../api/axios";

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
    firstName: string;
    lastName: string;
    username: string;
    email: string;
    password: string;
    confirmPassword: string;
}


export const login = async (data: LoginRequest) => {
  const response = await api.post("/Auth/login", data);
  return response.data;
};

export const register = async (data: RegisterRequest) => {
    const response = await api.post("/Auth/register", data);
    return response.data;
};