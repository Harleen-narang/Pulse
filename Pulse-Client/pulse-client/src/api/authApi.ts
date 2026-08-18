import api from "./api";

export const login = async (email: string, password: string) => {

    const response = await api.post("/Auth/login", {
        email,
        password
    });

    return response.data;
};

export const register = async (data: any) => {

    const response = await api.post("/Auth/register", data);

    return response.data;
};