import { createBrowserRouter, Navigate } from 'react-router-dom';
import MainLayout from '../layouts/MainLayout';
import AuthLayout from '../layouts/AuthLayout';
import DashboardPage from '../pages/DashboardPage';
import DiscoverPage from '../pages/DiscoverPage';
import StayPage from '../pages/StayPage';
import BuyLocalPage from '../pages/BuyLocalPage';
import FavoritesPage from '../pages/FavoritesPage';
import LoginPage from '../pages/LoginPage';
import RegisterPage from '../pages/RegisterPage';
import BusinessPage from '../pages/BusinessPage';
import PlaceDetailPage from '../pages/PlaceDetailPage';
import LocalProductDetailPage from '../pages/LocalProductDetailPage';
import CityRedirect from './CityRedirect';

export const router = createBrowserRouter([
  {
    path: '/',
    element: <CityRedirect />,
  },
  {
    element: <MainLayout />,
    children: [
      {
        path: '/cities/:citySlug',
        element: <DashboardPage />,
      },
      {
        path: '/cities/:citySlug/discover',
        element: <DiscoverPage />,
      },
      {
        path: '/cities/:citySlug/places/:placeId',
        element: <PlaceDetailPage />,
      },
      {
        path: '/cities/:citySlug/stay',
        element: <StayPage />,
      },
      {
        path: '/cities/:citySlug/buy-local',
        element: <BuyLocalPage />,
      },
      {
        path: '/cities/:citySlug/buy-local/:productId',
        element: <LocalProductDetailPage />,
      },
      {
        path: '/favorites',
        element: <FavoritesPage />,
      },
      {
        path: '/business',
        element: <BusinessPage />,
      },
    ],
  },
  {
    element: <AuthLayout />,
    children: [
      { path: '/login', element: <LoginPage /> },
      { path: '/register', element: <RegisterPage /> },
    ],
  },
  {
    path: '*',
    element: <Navigate to="/" replace />,
  },
]);
