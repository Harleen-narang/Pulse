import api from "./api";

export const createConversation = async (userId: string) => {
    const response = await api.post("/chat/conversation", {
        userId
    });

    return response.data.data;
};

export const getConversations = async () => {
    const response = await api.get("/chat/conversations");

    return response.data.data;
};

export const getMessages = async (conversationId: string) => {
    const response = await api.get(
        `/chat/messages/${conversationId}`
    );

    return response.data.data;
};

export const sendMessage = async (
    conversationId: string,
    content: string
) => {
    const response = await api.post("/chat/message", {
        conversationId,
        content
    });

    return response.data.data;
};

export const markConversationSeen = async (
    conversationId: string
) => {
    await api.put(
        `/chat/seen/${conversationId}`
    );
};
export async function getUnreadChatCount() {
    const response = await api.get("/Chat/unread-count");
    return response.data.data;
};