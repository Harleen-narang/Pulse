export interface UserProfile {
    id: string;
    firstName: string;
    lastName: string;
    username: string;
    bio: string;
    profileImageUrl: string;
    coverImageUrl: string;
    isVerified: boolean;
    isPrivate: boolean;
    lastSeen: string;

    postsCount: number;
    followersCount: number;
    followingCount: number;
}