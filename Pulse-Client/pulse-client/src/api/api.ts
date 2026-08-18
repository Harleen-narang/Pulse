import axios from "axios";

const api = axios.create({
    baseURL: "https://localhost:7011/api",
    headers: {
        "Content-Type": "application/json"
    }
});

api.interceptors.request.use((config) => {

    const token = localStorage.getItem("token");

    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }

    return config;
});
export const markConversationSeen = async (
    conversationId: string
) => {

    await api.post(
        `/chat/seen/${conversationId}`
    );

};
export default api;