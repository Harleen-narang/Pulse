import { Link } from "react-router-dom";

interface Props {
    open: boolean;
    users: any[];
    onClose: () => void;
}

export default function FollowersModal({
    open,
    users,
    onClose
}: Props) {

    if (!open) return null;

    return (
        <div className="fixed inset-0 bg-black/40 flex justify-center items-center z-50">

            <div className="bg-white rounded-xl w-[450px] max-h-[600px] overflow-y-auto">

                <div className="flex justify-between items-center p-5 border-b">

                    <h2 className="font-bold text-xl">
                        Followers
                    </h2>

                    <button onClick={onClose}>
                        ✕
                    </button>

                </div>

                {users.map(user => (

                    <Link
                        key={user.id}
                        to={`/profile/${user.id}`}
                        onClick={onClose}
                        className="flex items-center gap-4 p-4 hover:bg-gray-100"
                    >

                        <img
                            src={
                                user.profileImageUrl ||
                                `https://ui-avatars.com/api/?name=${user.firstName}`
                            }
                            className="w-12 h-12 rounded-full"
                        />

                        <div>

                            <div className="font-semibold">

                                {user.firstName} {user.lastName}

                            </div>

                            <div className="text-gray-500">

                                @{user.username}

                            </div>

                        </div>

                    </Link>

                ))}

            </div>

        </div>
    );
}