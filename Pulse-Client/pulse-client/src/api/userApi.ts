import api from "./api";

export const searchUsers = async (keyword: string) => {

    const response = await api.get(
        `/Users/search?keyword=${keyword}`
    );

    return response.data.data;
};