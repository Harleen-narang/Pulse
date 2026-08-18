import api from "./api";

export const getComments = async (postId: string) => {
    const response = await api.get(`/posts/${postId}/comments`);
    return response.data.data;
};
export const addComment = async (
    postId: string,
    content: string,
    parentCommentId?: string
) => {

    const response = await api.post(
        `/posts/${postId}/comments`,
        {
            content,
            parentCommentId
        }
    );

    return response.data.data;
};