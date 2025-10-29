import React, { useMemo } from 'react';
import {
  useReactTable,
  getCoreRowModel,
  flexRender,
  createColumnHelper,
} from '@tanstack/react-table';

import { TransactionLine, useTransactionLines } from './queries/TransactionLineQueries';

type DisplayTransactionLine = {
  id: number;
  transactionId: number;
  account: string;
  reference1: string;
  reference2: string;
  reference3: string;
  reference4: string;
  reference5: string;
  created: string;
};

const columnHelper = createColumnHelper<DisplayTransactionLine>();

const TransactionLinesTable: React.FC = () => {
  const { data: transactionLines = [], isLoading, error } = useTransactionLines();

  const displayData: DisplayTransactionLine[] = useMemo(() => {
    return transactionLines.map((line: TransactionLine) => ({
      id: line.id || 0,
      transactionId: line.transactionId || 0,
      account: line.account || '',
      reference1: line.reference1 || '',
      reference2: line.reference2 || '',
      reference3: line.reference3 || '',
      reference4: line.reference4 || '',
      reference5: line.reference5 || '',
      created: line.createAt || new Date().toISOString(),
    }));
  }, [transactionLines]);

  const columns = useMemo(
    () => [
      columnHelper.accessor('id', {
        header: 'ID',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('transactionId', {
        header: 'Transaction ID',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('account', {
        header: 'Account',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('reference1', {
        header: 'Reference 1',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference2', {
        header: 'Reference 2',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference3', {
        header: 'Reference 3',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference4', {
        header: 'Reference 4',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference5', {
        header: 'Reference 5',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('created', {
        header: 'Created',
        cell: (info) => new Date(info.getValue()).toLocaleDateString(),
      }),
    ],
    []
  );

  const table = useReactTable({
    data: displayData,
    columns,
    getCoreRowModel: getCoreRowModel(),
  });

  if (isLoading) {
    return (
      <div className="rules-table-container">
        <div className="table-header">
          <h3>Transaction Lines</h3>
        </div>
        <div className="loading">Loading transaction lines...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="rules-table-container">
        <div className="table-header">
          <h3>Transaction Lines</h3>
        </div>
        <div className="error">Error loading transaction lines: {error.message}</div>
      </div>
    );
  }

  return (
    <div className="rules-page">
      <div className="rules-table-container">
        <div className="table-header">
          <h3>Transaction Lines</h3>
        </div>
        <table className="rules-table">
          <thead>
            {table.getHeaderGroups().map((headerGroup) => (
              <tr key={headerGroup.id}>
                {headerGroup.headers.map((header) => (
                  <th key={header.id}>
                    {header.isPlaceholder
                      ? null
                      : flexRender(
                          header.column.columnDef.header,
                          header.getContext()
                        )}
                  </th>
                ))}
              </tr>
            ))}
          </thead>
          <tbody>
            {table.getRowModel().rows.map((row) => (
              <tr key={row.id}>
                {row.getVisibleCells().map((cell) => (
                  <td key={cell.id}>
                    {flexRender(cell.column.columnDef.cell, cell.getContext())}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default TransactionLinesTable;
