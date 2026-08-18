export interface Story {
    id: string;
    userId: string;
    username: string;
    profileImageUrl?: string;
    imageUrl: string;
    caption?: string;
    createdAt: string;
    expiresAt: string;
    isViewed: boolean;
    viewsCount: number;
}