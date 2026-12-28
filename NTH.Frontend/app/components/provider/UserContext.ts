import { createContext } from "react";
import { User0, type UserBasic } from "~/types";

const UserContext = createContext<{
  users: UserBasic[],
  usersMap: Map<number, UserBasic>,
  currentUser: UserBasic,
  setUsers: React.Dispatch<React.SetStateAction<UserBasic[]>>,
  updateCurrentUser: (newUser: UserBasic) => void,
  UpdateUserData: () => void,
}>
  ({
    users: [],
    usersMap: new Map(),
    currentUser: User0,
    setUsers: () => { },
    updateCurrentUser: () => { },
    UpdateUserData: () => { }
  });

export default UserContext;
