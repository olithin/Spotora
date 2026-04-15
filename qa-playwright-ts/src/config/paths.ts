import path from 'path';

export const AUTH_STATE_DIR = path.resolve(__dirname, '../../playwright/.auth');
export const USER_AUTH_STATE = path.join(AUTH_STATE_DIR, 'user.json');
