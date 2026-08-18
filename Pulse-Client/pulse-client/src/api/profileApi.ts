import api from "./api";

// export const getMyProfile = async () => {

//     const response = await api.get("/Users/profile");

//     return response.data;
// };
export async function getProfile(userId: string) {

    const response = await api.get(`/Users/${userId}`);

    return response.data.data;
}

export async function getUserPosts(userId: string) {

    const response = await api.get(`/Posts/user/${userId}`);

    return response.data.data;
}

export async function isFollowing(userId: string) {

    const response = await api.get(
        `/Follow/is-following/${userId}`
    );

    return response.data.data;
}

export async function followUser(userId: string) {

    await api.post(`/Follow/${userId}`);
}

export async function unfollowUser(userId: string) {

    await api.delete(`/Follow/${userId}`);
}
export async function getFollowers(userId: string) {

    const response = await api.get(`/Follow/followers/${userId}`);

    return response.data.data;
}

export async function getFollowing(userId: string) {

    const response = await api.get(`/Follow/following/${userId}`);

    return response.data.data;
}