export interface Notification {
    id: string;
    senderId: string;
    senderUsername: string;
    senderProfileImageUrl?: string;

    postId?: string;

    type: string;
    message: string;

    isRead: boolean;

    createdAt: string;
}