import api from "./api";

export const getFeed = async () => {

    const response = await api.get("/Posts/feed");

    return response.data.data;
};

export const likePost = async (postId: string) => {

    return await api.post(`/posts/${postId}/like`);
};

export const unlikePost = async (postId: string) => {

    return await api.delete(`/posts/${postId}/like`);
};

export const getLikes = async (postId: string) => {

    const response = await api.get(`/posts/${postId}/likes`);

    return response.data.data;
};
export async function deletePost(postId: string) {
    await api.delete(`/Posts/${postId}`);
}