import api from "./axios";

export async function getNotifications() {

    const response = await api.get("/Notification");

    return response.data.data;
}

export async function markNotificationRead(id: string) {

    await api.put(`/Notification/${id}/read`);
}

export async function markAllNotificationsRead() {

    await api.put("/Notification/read-all");
}

export async function getUnreadNotificationCount() {

    const response = await api.get("/Notification/unread-count");

    return response.data.data;
}
