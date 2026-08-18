import api from "./axios";

export async function createStory(
    imageUrl: string,
    caption: string
) {
    const response = await api.post("/Story", {
        imageUrl,
        caption
    });

    return response.data.data;
}

export async function getStoryFeed() {
    const response = await api.get("/Story/feed");
    return response.data.data;
}

export async function getUserStories(userId: string) {
    const response = await api.get(`/Story/${userId}`);
    return response.data.data;
}

export async function viewStory(storyId: string) {
    await api.post(`/Story/view/${storyId}`);
}

export async function deleteStory(storyId: string) {
    await api.delete(`/Story/${storyId}`);
}

export async function getStoryViewers(storyId: string) {
    const response = await api.get(`/Story/viewers/${storyId}`);
    return response.data.data;
}