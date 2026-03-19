import { describe, it, expect, vi, beforeEach } from 'vitest';

// ---------------------------------------------------------------------------
// Mock axiosInstance — must use vi.hoisted so the mock factory can reference it
// ---------------------------------------------------------------------------
const { mockAxios } = vi.hoisted(() => ({
  mockAxios: {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
    defaults: { baseURL: 'http://localhost:5000/api' },
  },
}));

vi.mock('@/providers/axiosInstance', () => ({
  axiosInstance: mockAxios,
}));

// ---------------------------------------------------------------------------
// Import the provider AFTER mocks are set up
// ---------------------------------------------------------------------------
import { dataProvider } from '@/providers/dataProvider';

describe('dataProvider', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  // =========================================================================
  // getList
  // =========================================================================
  describe('getList', () => {
    it('maps pagination params (page, pageSize)', async () => {
      mockAxios.get.mockResolvedValueOnce({
        data: { items: [{ id: 1 }], total: 1 },
      });

      await dataProvider.getList({
        resource: 'objects',
        pagination: { currentPage: 2, pageSize: 50 },
      });

      expect(mockAxios.get).toHaveBeenCalledWith('/objects', {
        params: expect.objectContaining({ page: 2, pageSize: 50 }),
      });
    });

    it('maps sorters to sort param format (field:order)', async () => {
      mockAxios.get.mockResolvedValueOnce({
        data: { items: [], total: 0 },
      });

      await dataProvider.getList({
        resource: 'objects',
        sorters: [
          { field: 'name', order: 'asc' },
          { field: 'createdAt', order: 'desc' },
        ],
      });

      expect(mockAxios.get).toHaveBeenCalledWith('/objects', {
        params: expect.objectContaining({
          sort: 'name:asc,createdAt:desc',
        }),
      });
    });

    it('maps filters to filter.field params', async () => {
      mockAxios.get.mockResolvedValueOnce({
        data: { items: [], total: 0 },
      });

      await dataProvider.getList({
        resource: 'objects',
        filters: [
          { field: 'status', operator: 'eq', value: 'active' },
          { field: 'type', operator: 'eq', value: 'building' },
        ],
      });

      expect(mockAxios.get).toHaveBeenCalledWith('/objects', {
        params: expect.objectContaining({
          'filter.status': 'active',
          'filter.type': 'building',
        }),
      });
    });

    it('returns { data, total } from API response', async () => {
      const items = [{ id: 1, name: 'Obj1' }, { id: 2, name: 'Obj2' }];
      mockAxios.get.mockResolvedValueOnce({
        data: { items, total: 42 },
      });

      const result = await dataProvider.getList({ resource: 'objects' });

      expect(result).toEqual({ data: items, total: 42 });
    });

    it('handles response without items wrapper (plain array)', async () => {
      const items = [{ id: 1 }, { id: 2 }];
      mockAxios.get.mockResolvedValueOnce({
        data: items,
      });

      const result = await dataProvider.getList({ resource: 'objects' });

      expect(result.data).toEqual(items);
      expect(result.total).toBe(2);
    });
  });

  // =========================================================================
  // getOne
  // =========================================================================
  describe('getOne', () => {
    it('calls GET /{resource}/{id} and returns data', async () => {
      const obj = { id: 5, name: 'Building A' };
      mockAxios.get.mockResolvedValueOnce({ data: obj });

      const result = await dataProvider.getOne({ resource: 'objects', id: 5 });

      expect(mockAxios.get).toHaveBeenCalledWith('/objects/5');
      expect(result).toEqual({ data: obj });
    });
  });

  // =========================================================================
  // create
  // =========================================================================
  describe('create', () => {
    it('calls POST /{resource} with variables and returns data', async () => {
      const newObj = { id: 10, name: 'New Object' };
      mockAxios.post.mockResolvedValueOnce({ data: newObj });

      const result = await dataProvider.create({
        resource: 'objects',
        variables: { name: 'New Object' },
      });

      expect(mockAxios.post).toHaveBeenCalledWith('/objects', { name: 'New Object' });
      expect(result).toEqual({ data: newObj });
    });
  });

  // =========================================================================
  // update
  // =========================================================================
  describe('update', () => {
    it('calls PUT /{resource}/{id} with variables and returns data', async () => {
      const updated = { id: 5, name: 'Updated' };
      mockAxios.put.mockResolvedValueOnce({ data: updated });

      const result = await dataProvider.update({
        resource: 'objects',
        id: 5,
        variables: { name: 'Updated' },
      });

      expect(mockAxios.put).toHaveBeenCalledWith('/objects/5', { name: 'Updated' });
      expect(result).toEqual({ data: updated });
    });
  });

  // =========================================================================
  // deleteOne
  // =========================================================================
  describe('deleteOne', () => {
    it('calls DELETE /{resource}/{id} and returns data', async () => {
      mockAxios.delete.mockResolvedValueOnce({ data: {} });

      const result = await dataProvider.deleteOne({ resource: 'objects', id: 5 });

      expect(mockAxios.delete).toHaveBeenCalledWith('/objects/5');
      expect(result).toEqual({ data: {} });
    });
  });

  // =========================================================================
  // getApiUrl
  // =========================================================================
  describe('getApiUrl', () => {
    it('returns the base URL from axios defaults', () => {
      const url = dataProvider.getApiUrl();

      expect(url).toBe('http://localhost:5000/api');
    });
  });
});
