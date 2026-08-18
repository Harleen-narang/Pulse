export interface Conversation {

    conversationId: string;

    userId: string;

    username: string;

    profileImageUrl?: string;

    lastMessage?: string;

    lastMessageAt?: string;
        unreadCount: number;
    hasUnread: boolean;
}