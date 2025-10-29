import React, { useMemo, useState } from 'react';
import Modal from 'react-modal';
import { QueryBuilder, RuleGroupType, Field } from 'react-querybuilder';
import 'react-querybuilder/dist/query-builder.css';
import { RuleBuilderField, useRuleFields } from './queries/RuleQueuries';
import { UpdateOperation, UpdateOperationType } from '../../api/api';

interface AddRuleModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (ruleData: RuleFormData) => void;
}

export interface RuleFormData {
  name: string;
  description: string;
  type: string;
  ruleJson: string;
  isActive: boolean;
  updates?: UpdateOperation[];
}

const initialQuery: RuleGroupType = {
  combinator: 'and',
  rules: [
  ]
};

const AddRuleModal: React.FC<AddRuleModalProps> = ({ isOpen, onClose, onSubmit }) => {
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    type: '',
    isActive: true,
  });
  const [query, setQuery] = useState<RuleGroupType>(initialQuery);
  const [updateOperations, setUpdateOperations] = useState<UpdateOperation[]>([]);

  // Fetch rule builder fields from API
  const { data: ruleBuilderFields = [], isLoading, error } = useRuleFields();

  const mapJsonLogicToQueryBuilder = (jsonLogicOp: string): string => {
    const reverseMap: { [key: string]: string } = {
      '==': '=',
      '!=': '!=',
      '<': '<',
      '<=': '<=',
      '>': '>',
      '>=': '>=',
      'in': 'in',
      'startsWith': 'beginsWith',
      'endsWith': 'endsWith',
      '!in': 'notIn'
    };
    return reverseMap[jsonLogicOp] || jsonLogicOp;
  };


  const fields: Field[] = useMemo(() => {
    return ruleBuilderFields.map((ruleField: RuleBuilderField) => ({
      name: ruleField.name || '',
      label: ruleField.label || '',
      inputType: ruleField.inputType || 'text',

      operators: ruleField.operators?.map(op => ({
        name: mapJsonLogicToQueryBuilder(op.name || ''),
        label: op.label || ''
      })),
      className: ruleField.name?.includes('.') ? 'collection-field' : ''
    }));
  }, [ruleBuilderFields]);


  const formatQueryToJsonLogic = (query: RuleGroupType) => {
    const mapOperatorToJsonLogic = (operator: string): string => {
      const operatorMap: { [key: string]: string } = {
        '=': '==',
        '!=': '!=',
        '<': '<',
        '<=': '<=',
        '>': '>',
        '>=': '>=',
        'contains': 'in',
        'beginsWith': 'startsWith',
        'endsWith': 'endsWith',
        'doesNotContain': '!in',
        'doesNotBeginWith': '!startsWith',
        'doesNotEndWith': '!endsWith',
        'null': '==',
        'notNull': '!=',
        'in': 'in',
        'notIn': '!in',
        'between': 'between',
        'notBetween': '!between'
      };
      return operatorMap[operator] || operator;
    };

    const processRule = (rule: any): any => {
      if ('rules' in rule) {
        // This is a group
        const combinator = rule.combinator.toLowerCase();
        const processedRules = rule.rules.map(processRule).filter(Boolean);

        // Group rules by collection
        const collectionRules: { [key: string]: any[] } = {};
        const topLevelRules: any[] = [];

        processedRules.forEach((processedRule: any) => {
          if (processedRule._collection) {
            const collection = processedRule._collection;
            if (!collectionRules[collection]) {
              collectionRules[collection] = [];
            }
            collectionRules[collection].push(processedRule.rule);
          } else {
            topLevelRules.push(processedRule);
          }
        });

        Object.keys(collectionRules).forEach(collection => {
          const collectionConditions = collectionRules[collection];
          topLevelRules.push({
            "some": [
              { "var": collection },
              collectionConditions.length === 1
                ? collectionConditions[0]
                : { [combinator]: collectionConditions }
            ]
          });
        });

        if (topLevelRules.length === 0) return null;
        if (topLevelRules.length === 1) return topLevelRules[0];
        return { [combinator]: topLevelRules };
      } else {
        const { field, operator, value } = rule;

        const parts = field.split('.');
        if (parts.length > 1) {
          const collection = parts[0];
          const property = parts[1];

          // Map operator to JSON Logic format
          const jsonLogicOp = mapOperatorToJsonLogic(operator);

          let ruleObj;
          if (jsonLogicOp === 'in' && typeof value === 'string') {
            // Handle "in" operator with array values (comma-separated string to array)
            const arrayValue = value.split(',').map(v => v.trim());
            ruleObj = {
              [jsonLogicOp]: [
                { "var": property },
                arrayValue
              ]
            };
          } else {
            ruleObj = {
              [jsonLogicOp]: [
                { "var": property },
                value
              ]
            };
          }

          return {
            _collection: collection,
            rule: ruleObj
          };
        } else {
          const jsonLogicOp = mapOperatorToJsonLogic(operator);
          return {
            [jsonLogicOp]: [
              { "var": field },
              value
            ]
          };
        }
      }
    };

    return processRule(query);
  };

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value, type } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? (e.target as HTMLInputElement).checked : value,
    }));
  };


  const handleAddUpdateOperation = () => {
    setUpdateOperations([
      ...updateOperations,
      {
        target: '',
        operation: UpdateOperationType.Assign,
        sources: [],
        value: '',
      },
    ]);
  };

  const handleRemoveUpdateOperation = (index: number) => {
    setUpdateOperations(updateOperations.filter((_, i) => i !== index));
  };


  const handleUpdateOperationChange = (
    index: number,
    field: keyof UpdateOperation,
    value: any
  ) => {
    const updated = [...updateOperations];
    updated[index] = {
      ...updated[index],
      [field]: value,
    };
    setUpdateOperations(updated);
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    // Format query to JSONLogic with custom formatter
    const jsonLogic = formatQueryToJsonLogic(query);

    const ruleData: RuleFormData = {
      ...formData,
      ruleJson: JSON.stringify(jsonLogic),
      updates: updateOperations.length > 0 ? updateOperations : undefined,
    };

    onSubmit(ruleData);
    handleClose();
  };

  const handleClose = () => {
    setFormData({
      name: '',
      description: '',
      type: '',
      isActive: true,
    });
    setQuery(initialQuery);
    setUpdateOperations([]);
    onClose();
  };

  return (
    <Modal
      isOpen={isOpen}
      onRequestClose={handleClose}
      contentLabel="Add New Rule"
      className="modal-content rule-builder-modal"
      overlayClassName="modal-overlay"
      ariaHideApp={false}
    >
      <div className="modal-header">
        <h2>Add New Rule</h2>
        <button className="modal-close-btn" onClick={handleClose}>
          ×
        </button>
      </div>

      <form onSubmit={handleSubmit} className="modal-form">
        <div className="form-group">
          <label htmlFor="name">Rule Name *</label>
          <input
            type="text"
            id="name"
            name="name"
            value={formData.name}
            onChange={handleInputChange}
            required
            className="form-input"
            placeholder="Enter rule name"
          />
        </div>

        <div className="form-group">
          <label htmlFor="description">Description</label>
          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleInputChange}
            className="form-textarea"
            placeholder="Enter rule description"
            rows={3}
          />
        </div>

        <div className="form-group query-builder-group">
          <label>Rule Conditions</label>
          <div className="query-builder-container">
            {isLoading ? (
              <div className="loading">Loading fields...</div>
            ) : error ? (
              <div className="error">Error loading fields: {error.message}</div>
            ) : (
              <QueryBuilder
                fields={fields}
                query={query}
                onQueryChange={setQuery}
                showCombinatorsBetweenRules={false}
                showNotToggle={false}
                addRuleToNewGroups
              />
            )}
          </div>
        </div>

        <div className="form-group update-operations-group">
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '10px' }}>
            <label>Update Operations</label>
            <button
              type="button"
              className="btn btn-secondary"
              onClick={handleAddUpdateOperation}
              style={{ padding: '5px 15px', fontSize: '14px' }}
            >
              + Add Operation
            </button>
          </div>

          {updateOperations.length === 0 ? (
            <div style={{ padding: '15px', background: '#f5f5f5', borderRadius: '4px', textAlign: 'center', color: '#666' }}>
              No update operations defined. Click "Add Operation" to define field updates.
            </div>
          ) : (
            <div className="update-operations-list">
              {updateOperations.map((operation, index) => (
                <div key={index} className="update-operation-item" style={{
                  border: '1px solid #ddd',
                  borderRadius: '4px',
                  padding: '15px',
                  marginBottom: '10px',
                  background: '#fafafa'
                }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '10px' }}>
                    <strong>Operation #{index + 1}</strong>
                    <button
                      type="button"
                      className="btn btn-danger"
                      onClick={() => handleRemoveUpdateOperation(index)}
                      style={{ padding: '3px 10px', fontSize: '12px' }}
                    >
                      Remove
                    </button>
                  </div>

                  <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '10px' }}>
                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>Target Field *</label>
                      <select
                        className="form-input"
                        value={operation.target || ''}
                        onChange={(e) => handleUpdateOperationChange(index, 'target', e.target.value)}
                        style={{ fontSize: '13px' }}
                      >
                        <option value="">Select target field...</option>
                        {fields.map((field) => (
                          <option key={field.name} value={field.name}>
                            {field.label || field.name}
                          </option>
                        ))}
                      </select>
                    </div>

                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>Operation Type *</label>
                      <select
                        className="form-input"
                        value={operation.operation || UpdateOperationType.Assign}
                        onChange={(e) => handleUpdateOperationChange(index, 'operation', e.target.value as UpdateOperationType)}
                        style={{ fontSize: '13px' }}
                      >
                        <option value={UpdateOperationType.Assign}>Assign</option>
                        <option value={UpdateOperationType.Prefix}>Prefix</option>
                        <option value={UpdateOperationType.Suffix}>Suffix</option>
                        <option value={UpdateOperationType.Concatenate}>Concatenate</option>
                        <option value={UpdateOperationType.SetValue}>Set Value</option>
                      </select>
                    </div>

                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>
                        Source Field{operation.operation === UpdateOperationType.Concatenate ? 's' : ''}
                        {(operation.operation === UpdateOperationType.Prefix ||
                          operation.operation === UpdateOperationType.Suffix ||
                          operation.operation === UpdateOperationType.Assign ||
                          operation.operation === UpdateOperationType.Concatenate) && ' *'}
                      </label>

                      {operation.operation === UpdateOperationType.Concatenate ? (
                        // Multi-select for Concatenate operation
                        <>
                          <select
                            className="form-input"
                            value=""
                            onChange={(e) => {
                              if (e.target.value) {
                                const currentSources = operation.sources || [];
                                // Only add if not already in the list
                                if (!currentSources.includes(e.target.value)) {
                                  handleUpdateOperationChange(index, 'sources', [...currentSources, e.target.value]);
                                }
                                e.target.value = ''; // Reset selection
                              }
                            }}
                            style={{ fontSize: '13px' }}
                          >
                            <option value="">Add source field...</option>
                            {fields.map((field) => (
                              <option key={field.name} value={field.name}>
                                {field.label || field.name}
                              </option>
                            ))}
                          </select>

                          {/* Display selected sources in order */}
                          {operation.sources && operation.sources.length > 0 && (
                            <div style={{ marginTop: '8px', padding: '8px', background: '#f0f0f0', borderRadius: '4px' }}>
                              <div style={{ fontSize: '11px', color: '#666', marginBottom: '6px', fontWeight: 'bold' }}>
                                Selected fields (in order):
                              </div>
                              {operation.sources.map((source, sourceIndex) => {
                                const field = fields.find(f => f.name === source);
                                return (
                                  <div
                                    key={sourceIndex}
                                    style={{
                                      display: 'flex',
                                      alignItems: 'center',
                                      justifyContent: 'space-between',
                                      padding: '4px 8px',
                                      background: '#fff',
                                      border: '1px solid #ddd',
                                      borderRadius: '3px',
                                      marginBottom: '4px',
                                      fontSize: '12px'
                                    }}
                                  >
                                    <span>
                                      <strong>{sourceIndex + 1}.</strong> {field?.label || source}
                                    </span>
                                    <button
                                      type="button"
                                      onClick={() => {
                                        const newSources = operation.sources?.filter((_, i) => i !== sourceIndex) || [];
                                        handleUpdateOperationChange(index, 'sources', newSources);
                                      }}
                                      style={{
                                        background: 'transparent',
                                        border: 'none',
                                        color: '#d9534f',
                                        cursor: 'pointer',
                                        fontSize: '16px',
                                        padding: '0 4px',
                                        lineHeight: '1'
                                      }}
                                      title="Remove"
                                    >
                                      ×
                                    </button>
                                  </div>
                                );
                              })}
                            </div>
                          )}
                          <small style={{ fontSize: '11px', color: '#666', marginTop: '4px', display: 'block' }}>
                            Select fields in the order you want them concatenated
                          </small>
                        </>
                      ) : (
                        // Single select for other operations
                        <>
                          <select
                            className="form-input"
                            value={operation.sources?.[0] || ''}
                            onChange={(e) => {
                              // Replace with single selection
                              handleUpdateOperationChange(index, 'sources', e.target.value ? [e.target.value] : []);
                            }}
                            disabled={operation.operation === UpdateOperationType.SetValue}
                            style={{ fontSize: '13px' }}
                          >
                            <option value="">Select source field...</option>
                            {fields.map((field) => (
                              <option key={field.name} value={field.name}>
                                {field.label || field.name}
                              </option>
                            ))}
                          </select>
                          <small style={{ fontSize: '11px', color: '#666', marginTop: '4px', display: 'block' }}>
                            Select the source field for this operation
                          </small>
                        </>
                      )}
                    </div>

                    <div className="form-group">
                      <label style={{ fontSize: '13px' }}>
                        Value
                        {(operation.operation === UpdateOperationType.Prefix ||
                          operation.operation === UpdateOperationType.Suffix ||
                          operation.operation === UpdateOperationType.SetValue ||
                          operation.operation === UpdateOperationType.Concatenate) && ' *'}
                      </label>
                      <input
                        type="text"
                        className="form-input"
                        placeholder={
                          operation.operation === UpdateOperationType.Prefix ? 'e.g., SE' :
                          operation.operation === UpdateOperationType.Suffix ? 'e.g., _COMPLETE' :
                          operation.operation === UpdateOperationType.Concatenate ? 'e.g., - (separator)' :
                          operation.operation === UpdateOperationType.SetValue ? 'e.g., PROCESSED' :
                          'Not applicable'
                        }
                        value={operation.value || ''}
                        onChange={(e) => handleUpdateOperationChange(index, 'value', e.target.value)}
                        disabled={operation.operation === UpdateOperationType.Assign}
                        style={{ fontSize: '13px' }}
                      />
                    </div>
                  </div>

                  <div style={{ marginTop: '10px', padding: '8px', background: '#e8f4f8', borderRadius: '3px', fontSize: '12px' }}>
                    <strong>Help:</strong>
                    {operation.operation === UpdateOperationType.Assign && ' Assigns the value from the source field to the target field.'}
                    {operation.operation === UpdateOperationType.Prefix && ' Adds the specified value as a prefix to the source field value.'}
                    {operation.operation === UpdateOperationType.Suffix && ' Adds the specified value as a suffix to the source field value.'}
                    {operation.operation === UpdateOperationType.Concatenate && ' Concatenates multiple source fields using the value as a separator.'}
                    {operation.operation === UpdateOperationType.SetValue && ' Sets the target field to the specified static value.'}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="modal-actions">
          <button type="button" className="btn btn-secondary" onClick={handleClose}>
            Cancel
          </button>
          <button type="submit" className="btn btn-primary">
            Save
          </button>
        </div>
      </form>
    </Modal>
  );
};

export default AddRuleModal;