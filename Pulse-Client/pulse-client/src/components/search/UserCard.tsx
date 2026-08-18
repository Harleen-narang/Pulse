import { User } from "../../types/User";
import { Link } from "react-router-dom";

interface Props {
    user: User;
}

export default function UserCard({ user }: Props) {

    return (

        <Link
            to={`/profile/${user.id}`}
            className="flex items-center justify-between p-3 hover:bg-gray-100 rounded-xl"
        >

            <div className="flex items-center gap-3">

                <img
                    src={
                        user.profileImageUrl ||
                        "https://ui-avatars.com/api/?name=" +
                        user.firstName
                    }
                    className="w-12 h-12 rounded-full object-cover"
                />

                <div>

                    <div className="font-semibold flex items-center gap-1">

                        {user.firstName} {user.lastName}

                        {user.isVerified && (
                            <span className="text-blue-600">
                                ✔
                            </span>
                        )}

                    </div>

                    <div className="text-gray-500">

                        @{user.username}

                    </div>

                </div>

            </div>

        </Link>

    );

}